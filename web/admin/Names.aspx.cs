using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PkmnFoundations.Data;
using PkmnFoundations.Structures;
using PkmnFoundations.Support;
using PkmnFoundations.Web;
using PkmnFoundations.Wfc;

namespace PkmnFoundations.GTS.admin
{
    public partial class Names : AdminPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!AdminHelper.IsModerator(Context)) throw new WebException(403);
            litMessage.Text = "";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            rptGts.Visible = false;
            if (!IsPostBack) Bind();
        }

        private void Bind()
        {
            KeyValuePair<string, string>[] blocked = Database.Instance.GetBlockedNames();
            rptBlocked.DataSource = blocked;
            rptBlocked.DataBind();
            rptBlocked.Visible = blocked.Length > 0;
            phNoneBlocked.Visible = blocked.Length == 0;

            KeyValuePair<string, string>[] allowed = Database.Instance.GetAllowedNames();
            rptAllowed.DataSource = allowed;
            rptAllowed.DataBind();
            rptAllowed.Visible = allowed.Length > 0;
            phNoneAllowed.Visible = allowed.Length == 0;
        }

        private bool ReadForm(out string name, out string reason)
        {
            name = txtName.Text.Trim();
            reason = txtReason.Text.Trim();

            if (name.Length > 10)
            {
                litMessage.Text = "Names can't be longer than 10 characters."; return false;
            }
            if (NameFilter.Normalize(name).Length == 0)
            {
                litMessage.Text = "Please enter a name with at least one letter, number or symbol."; return false;
            }
            if (reason.Length == 0)
            {
                litMessage.Text = "Please enter a reason."; return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtName.Text = "";
            txtReason.Text = "";
            Bind();
        }

        protected void btnBlock_Click(object sender, EventArgs e)
        {
            string name, reason;
            if (!ReadForm(out name, out reason)) return;

            Database.Instance.AddBlockedName(name, reason);
            AdminHelper.Log(User.Identity.Name, "Blocked name", String.Format("{0}: {1}", name, reason));
            litMessage.Text = Common.HtmlEncode(String.Format("Blocked {0}.", name));
            ClearForm();
        }

        protected void btnAllow_Click(object sender, EventArgs e)
        {
            string name, reason;
            if (!ReadForm(out name, out reason)) return;

            Database.Instance.AddAllowedName(name, reason);
            AdminHelper.Log(User.Identity.Name, "Allowed name", String.Format("{0}: {1}", name, reason));
            litMessage.Text = Common.HtmlEncode(String.Format("Allowed {0}.", name));
            ClearForm();
        }

        /// <summary>
        /// Gets the names to import which can be used and aren't on the list yet.
        /// </summary>
        private bool ReadImport(KeyValuePair<string, string>[] existing, string list, out string[] names)
        {
            names = null;
            string[] lines = txtImport.Text.Split('\n').Select(s => s.Trim()).Where(s => s.Length > 0).ToArray();
            if (lines.Length == 0)
            {
                litMessage.Text = "Please enter some names to import."; return false;
            }
            if (txtImportReason.Text.Trim().Length == 0)
            {
                litMessage.Text = "Please enter a reason."; return false;
            }

            HashSet<string> seen = new HashSet<string>(existing.Select(pair => NameFilter.Normalize(pair.Key)));
            names = lines.Where(s => s.Length <= 10 && NameFilter.Normalize(s).Length > 0 && seen.Add(NameFilter.Normalize(s))).ToArray();
            m_skipped = lines.Length - names.Length;
            if (names.Length == 0)
            {
                litMessage.Text = String.Format("None of these names can be added to the {0} list. They're already on it or too long.", list); return false;
            }
            return true;
        }

        private int m_skipped;

        private void FinishImport(string[] names, string list, string reason)
        {
            AdminHelper.Log(User.Identity.Name, String.Format("Imported to {0} list", list),
                String.Format("{0} name{1}: {2}", names.Length, names.Length == 1 ? "" : "s", reason));
            litMessage.Text = String.Format("Added {0} name{1} to the {2} list and skipped {3}.",
                names.Length, names.Length == 1 ? "" : "s", list, m_skipped);
            txtImport.Text = "";
            txtImportReason.Text = "";
            Bind();
        }

        protected void btnImportBlock_Click(object sender, EventArgs e)
        {
            string[] names;
            if (!ReadImport(Database.Instance.GetBlockedNames(), "block", out names)) return;

            string reason = txtImportReason.Text.Trim();
            Database.Instance.AddBlockedNames(names, reason);
            FinishImport(names, "block", reason);
        }

        protected void btnImportAllow_Click(object sender, EventArgs e)
        {
            string[] names;
            if (!ReadImport(Database.Instance.GetAllowedNames(), "allow", out names)) return;

            string reason = txtImportReason.Text.Trim();
            Database.Instance.AddAllowedNames(names, reason);
            FinishImport(names, "allow", reason);
        }

        private NameFilter m_filter;

        private NameFilter GetFilter()
        {
            return new NameFilter(
                Database.Instance.GetBlockedNames().Select(pair => pair.Key),
                Database.Instance.GetAllowedNames().Select(pair => pair.Key));
        }

        protected void btnTest_Click(object sender, EventArgs e)
        {
            string name = txtTest.Text.Trim();
            if (name.Length == 0)
            {
                litTest.Text = "Please enter a name."; return;
            }

            NameFilter filter = GetFilter();
            string blocked = filter.FindBlocked(name);
            string result;
            if (filter.IsAllowed(name))
                result = String.Format("{0} is fine. It's on the allow list.", name);
            else if (blocked == null)
                result = String.Format("{0} is fine.", name);
            else
            {
                result = String.Format("{0} is blocked by {1}.", name, blocked);
                if (AppStateHelper.Pokedex(Application).Species.Values.Any(species => NameFilter.IsSpeciesName(species, name)))
                    result += " It's still fine as the name of a Pokémon of that species.";
            }
            litTest.Text = Common.HtmlEncode(result);
        }

        protected void btnCheckGts_Click(object sender, EventArgs e)
        {
            Pokedex.Pokedex pokedex = AppStateHelper.Pokedex(Application);
            m_filter = GetFilter();

            List<GtsRecordBase> records = new List<GtsRecordBase>();
            records.AddRange(Database.Instance.GtsSearch4(pokedex, 0, 0, Genders.Either, 0, 0, 0, 0));
            records.AddRange(Database.Instance.GtsSearch5(pokedex, 0, 0, Genders.Either, 0, 0, 0, 0));
            GtsRecordBase[] found = records.Where(record => GetBlockedNames(record).Count > 0).ToArray();

            litGts.Text = String.Format("Checked {0} Pokémon and found {1} with blocked names.", records.Count, found.Length);
            rptGts.DataSource = found;
            rptGts.DataBind();
            rptGts.Visible = found.Length > 0;
        }

        private List<string> GetBlockedNames(GtsRecordBase record)
        {
            List<string> result = new List<string>();
            if (m_filter.IsBlocked(record.TrainerName)) result.Add("Trainer name: " + record.TrainerName);
            try
            {
                if (m_filter.IsBlocked(record.Pokemon.TrainerName)) result.Add("OT name: " + record.Pokemon.TrainerName);
                if (m_filter.IsNicknameBlocked(record.Pokemon)) result.Add("Nickname: " + record.Pokemon.Nickname);
            }
            catch (Exception)
            {
                // The Pokémon's data is damaged so its names can't be read.
            }
            return result;
        }

        protected string CreateBlockedNames(GtsRecordBase record)
        {
            return String.Join("<br />", GetBlockedNames(record).Select(s => Common.HtmlEncode(s)).ToArray());
        }

        protected string CreateSpecies(GtsRecordBase record)
        {
            Pokedex.Pokedex pokedex = AppStateHelper.Pokedex(Application);
            string name = pokedex.Species.ContainsKey(record.Species) ? pokedex.Species[record.Species].Name.ToString() : "???";
            return Common.HtmlEncode(String.Format("{0} (#{1})", name, record.Species));
        }

        protected string CreateGeneration(GtsRecordBase record)
        {
            return record is GtsRecord4 ? "4" : "5";
        }

        protected string CreateDetails(GtsRecordBase record)
        {
            return String.Format("<a href=\"{0}\" target=\"_blank\">Details</a>", Common.HtmlEncode(Common.ResolveUrl(
                String.Format("~/gts/Pokemon.aspx?g={0}&offer={1}", CreateGeneration(record), record.TradeId))));
        }

        protected void rptBlocked_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string name = (string)e.CommandArgument;
            if (Database.Instance.RemoveBlockedName(name))
            {
                AdminHelper.Log(User.Identity.Name, "Removed from block list", name);
                litMessage.Text = Common.HtmlEncode(String.Format("Removed {0} from the block list.", name));
            }
            Bind();
        }

        protected void rptAllowed_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string name = (string)e.CommandArgument;
            if (Database.Instance.RemoveAllowedName(name))
            {
                AdminHelper.Log(User.Identity.Name, "Removed from allow list", name);
                litMessage.Text = Common.HtmlEncode(String.Format("Removed {0} from the allow list.", name));
            }
            Bind();
        }
    }
}
