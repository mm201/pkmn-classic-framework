using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PkmnFoundations.Admin;
using PkmnFoundations.Data;
using PkmnFoundations.Web;

namespace PkmnFoundations.GTS.admin
{
    public partial class Admins : AdminPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!AdminHelper.IsAdministrator(Context)) throw new WebException(403);
            litMessage.Text = "";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Bind();
        }

        private void Bind()
        {
            rptAdmins.DataSource = Database.Instance.AdminGetAll();
            rptAdmins.DataBind();

            AdminInvite[] invites = Database.Instance.AdminGetInvites();
            rptInvites.DataSource = invites;
            rptInvites.DataBind();
            phInvites.Visible = invites.Length > 0;
        }

        protected void btnInvite_Click(object sender, EventArgs e)
        {
            AdminLevels level = ddlLevel.SelectedValue == "Administrator" ? AdminLevels.Administrator : AdminLevels.Moderator;
            string code = AdminHelper.CreateInvite(User.Identity.Name, level);
            AdminHelper.Log(User.Identity.Name, "Created invite", level.ToString());

            litInviteLink.Text = Common.HtmlEncode(Request.Url.GetLeftPart(UriPartial.Authority) +
                ResolveUrl("~/account/Register.aspx") + "?code=" + HttpUtility.UrlEncode(code));
            phInvite.Visible = true;
            Bind();
        }

        protected void rptAdmins_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            phInvite.Visible = false;

            uint id = Convert.ToUInt32(e.CommandArgument);
            WebAdmin admin = Database.Instance.AdminGet(id);
            if (admin == null)
            {
                Bind(); return;
            }

            bool success;
            string action;
            switch (e.CommandName)
            {
                case "Promote":
                    success = Database.Instance.AdminSetLevel(id, AdminLevels.Administrator);
                    action = "Made administrator";
                    break;
                case "Demote":
                    success = Database.Instance.AdminSetLevel(id, AdminLevels.Moderator);
                    action = "Made moderator";
                    break;
                case "Remove":
                    success = Database.Instance.AdminDelete(id);
                    action = "Removed admin";
                    break;
                default:
                    throw new WebException(400);
            }

            if (success)
                AdminHelper.Log(User.Identity.Name, action, admin.Username);
            else
                litMessage.Text = "There must be at least one administrator.";
            Bind();
        }

        protected void rptInvites_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            phInvite.Visible = false;

            if (Database.Instance.AdminDeleteInvite(Convert.ToUInt32(e.CommandArgument)))
                AdminHelper.Log(User.Identity.Name, "Revoked invite", null);
            Bind();
        }
    }
}
