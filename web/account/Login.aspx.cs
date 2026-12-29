using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using PkmnFoundations.Admin;

namespace PkmnFoundations.Web.account
{
    public partial class Login : AdminPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            litMessage.Text = "";

            bool loggedIn = AdminHelper.IsModerator(Context);
            phLogin.Visible = !loggedIn;
            phLogout.Visible = loggedIn;
            if (!loggedIn) return;

            litUsername.Text = Common.HtmlEncode(User.Identity.Name);
            litLevel.Text = AdminHelper.IsAdministrator(Context) ? "Administrator" : "Moderator";
            if (!IsPostBack && Request.QueryString["ReturnUrl"] != null)
                litMessage.Text = "You don't have permission to view this page.";
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            WebAdmin admin = AdminHelper.CheckLogin(Context, txtUsername.Text.Trim(), txtPassword.Text);
            if (admin == null)
            {
                litMessage.Text = "The username or password is incorrect, or there were too many attempts. Please try again later.";
                return;
            }

            AdminHelper.Login(Context, admin);
            Response.Redirect(FormsAuthentication.GetRedirectUrl(admin.Username, false));
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/account/Login.aspx");
        }
    }
}
