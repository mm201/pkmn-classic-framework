using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PkmnFoundations.Data;
using PkmnFoundations.Web;
using PkmnFoundations.Wfc;

namespace PkmnFoundations.GTS.admin
{
    public partial class Trainers : AdminPage
    {
        private const int HISTORY_COUNT = 50;

        private List<GtsRecordBase> m_current = new List<GtsRecordBase>();
        private bool m_single_trainer = false;

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!AdminHelper.IsModerator(Context)) throw new WebException(403);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            string search = (Request.QueryString["q"] ?? "").Trim();
            int pid;

            if (Int32.TryParse(Request.QueryString["pid"], out pid))
            {
                txtSearch.Text = pid.ToString();
                m_single_trainer = true;
                BindTrainers(Database.Instance.TrainerSearch(pid));
                BindTrades(pid);
            }
            else if (search.Length > 0)
            {
                txtSearch.Text = search;
                // Names can be numbers too.
                IEnumerable<TrainerSummary> trainers = Database.Instance.TrainerSearch(search);
                if (Int32.TryParse(search, out pid))
                    trainers = Database.Instance.TrainerSearch(pid).Concat(trainers.Where(trainer => trainer.PID != pid));
                BindTrainers(trainers.ToArray());
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/admin/Trainers.aspx?q=" + HttpUtility.UrlEncode(txtSearch.Text.Trim()));
        }

        private void BindTrainers(TrainerSummary[] trainers)
        {
            rptTrainers.DataSource = trainers;
            rptTrainers.DataBind();
            phTrainers.Visible = trainers.Length > 0;
            phNone.Visible = trainers.Length == 0;
        }

        private void BindTrades(int pid)
        {
            Pokedex.Pokedex pokedex = AppStateHelper.Pokedex(Application);
            List<GtsRecordBase> records = new List<GtsRecordBase>();

            GtsRecordBase current4 = Database.Instance.GtsDataForUser4(pokedex, pid);
            GtsRecordBase current5 = Database.Instance.GtsDataForUser5(pokedex, pid);
            if (current4 != null) m_current.Add(current4);
            if (current5 != null) m_current.Add(current5);

            records.AddRange(Database.Instance.GtsGetHistory4(pokedex, pid, HISTORY_COUNT));
            records.AddRange(Database.Instance.GtsGetHistory5(pokedex, pid, HISTORY_COUNT));
            // Pokémon waiting to be received are already in the history too.
            records.RemoveAll(record => record.IsExchanged != 0 && m_current.Any(current =>
                current.IsExchanged != 0 && current.GetType() == record.GetType() &&
                current.TimeExchanged == record.TimeExchanged));
            records.InsertRange(0, m_current);

            rptTrades.DataSource = records;
            rptTrades.DataBind();
            phTrades.Visible = records.Count > 0;
        }

        protected string CreateConsole(TrainerSummary trainer)
        {
            if (trainer.MacAddress == null) return "Unknown";
            string result = AdminHelper.FormatMacAddress(trainer.MacAddress);
            if (!m_single_trainer) return result; // too slow for long lists
            int others = AdminHelper.CountOtherTrainers(new[] { trainer.MacAddress }, trainer.PID);
            if (others > 0) result += String.Format(" (shared with {0} other{1})", others, others == 1 ? "" : "s");
            return result;
        }

        protected string CreateLastSeen(TrainerSummary trainer)
        {
            return trainer.LastSeen == null ? "Unknown" : FormatDate(trainer.LastSeen);
        }

        protected string CreateStatus(TrainerSummary trainer)
        {
            byte[] mac = trainer.MacAddress;
            if (Database.Instance.CheckBanStatus(trainer.PID).Level > BanLevels.Restricted) return "Banned";
            if (mac != null && Database.Instance.CheckBanStatus(mac).Level > BanLevels.Restricted) return "Console banned";
            return "";
        }

        protected string CreateSpecies(GtsRecordBase record)
        {
            Pokedex.Pokedex pokedex = AppStateHelper.Pokedex(Application);
            // Species is what was traded away for exchanged records.
            ushort species = record.IsExchanged != 0 ? record.RequestedSpecies : record.Species;
            string name = pokedex.Species.ContainsKey(species) ? pokedex.Species[species].Name.ToString() : "???";
            return Common.HtmlEncode(String.Format("{0} (#{1})", name, species));
        }

        protected string CreateLevel(GtsRecordBase record)
        {
            if (record.IsExchanged == 0) return record.Level.ToString();
            try
            {
                return record.Pokemon.Level.ToString();
            }
            catch
            {
                return "???";
            }
        }

        protected string CreateGeneration(GtsRecordBase record)
        {
            return record is GtsRecord4 ? "4" : "5";
        }

        protected string CreateType(GtsRecordBase record)
        {
            if (m_current.Any(current => ReferenceEquals(current, record))) return record.IsExchanged != 0 ? "Waiting to be received" : "On offer";
            return record.IsExchanged != 0 ? "Received" : "Offered in the past";
        }

        protected string CreateDetails(GtsRecordBase record)
        {
            return String.Format("<a href=\"{0}\" target=\"_blank\">Details</a>", Common.HtmlEncode(Common.ResolveUrl(
                String.Format("~/gts/Pokemon.aspx?g={0}&{1}={2}", CreateGeneration(record),
                record.IsExchanged != 0 ? "exchange" : "offer", record.TradeId))));
        }
    }
}
