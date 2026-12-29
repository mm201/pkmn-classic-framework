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
    public partial class Bans : AdminPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!AdminHelper.IsModerator(Context)) throw new WebException(403);
            litMessage.Text = "";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            txtPid.Text = Request.QueryString["pid"] ?? "";
            Bind();
        }

        private void Bind()
        {
            KeyValuePair<int, BanStatus>[] bans = Database.Instance.GetPidBans();
            rptBans.DataSource = bans;
            rptBans.DataBind();
            rptBans.Visible = bans.Length > 0;
            phNone.Visible = bans.Length == 0;

            KeyValuePair<byte[], BanStatus>[] consoles = Database.Instance.GetMacBans();
            rptConsoles.DataSource = consoles;
            rptConsoles.DataBind();
            phConsoles.Visible = consoles.Length > 0;
        }

        protected void btnBan_Click(object sender, EventArgs e)
        {
            int pid;
            if (!Int32.TryParse(txtPid.Text.Trim(), out pid))
            {
                litMessage.Text = "The pid must be a number."; return;
            }

            string reason = txtReason.Text.Trim();
            if (reason.Length == 0)
            {
                litMessage.Text = "Please enter a reason."; return;
            }

            byte[][] consoles = chkConsole.Checked ? AdminHelper.GetConsoles(pid) : new byte[0][];
            string question = ConfirmConsoles(consoles, pid, "Ban");
            if (question != null)
            {
                litMessage.Text = question; return;
            }

            int days = Convert.ToInt32(ddlLength.SelectedValue);
            DateTime? expires = null;
            if (days > 0) expires = DateTime.UtcNow.AddDays(days);

            Database.Instance.AddBan(pid, new BanStatus(BanLevels.Banned, reason, expires));
            AdminHelper.Log(User.Identity.Name, "Banned trainer",
                String.Format("pid {0}, {1}: {2}", pid, ddlLength.SelectedItem.Text, reason));

            foreach (byte[] mac in consoles)
            {
                Database.Instance.AddBan(mac, new BanStatus(BanLevels.Banned, reason, expires));
                AdminHelper.Log(User.Identity.Name, "Banned console",
                    String.Format("{0} (pid {1}), {2}: {3}", AdminHelper.FormatMacAddress(mac), pid, ddlLength.SelectedItem.Text, reason));
            }

            litMessage.Text = String.Format("Banned pid {0}.", pid);
            if (consoles.Length > 0)
                litMessage.Text = String.Format("Banned pid {0} and their console.", pid);
            else if (chkConsole.Checked)
                litMessage.Text = String.Format("Banned pid {0}, but their console isn't known.", pid);
            chkConsole.Checked = false;
            txtPid.Text = "";
            txtReason.Text = "";
            Bind();
        }

        protected void rptBans_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pid = Convert.ToInt32(e.CommandArgument);
            if (Database.Instance.RemoveBan(pid))
            {
                AdminHelper.Log(User.Identity.Name, "Lifted ban", String.Format("pid {0}", pid));
                litMessage.Text = String.Format("Lifted the ban on pid {0}.", pid);
            }
            Bind();
        }

        protected void rptConsoles_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string mac = (string)e.CommandArgument;
            if (Database.Instance.RemoveBan(AdminHelper.ParseMacAddress(mac)))
            {
                AdminHelper.Log(User.Identity.Name, "Lifted console ban", mac);
                litMessage.Text = String.Format("Lifted the ban on console {0}.", mac);
            }
            Bind();
        }
    }
}
