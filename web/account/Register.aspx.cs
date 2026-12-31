using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PkmnFoundations.Admin;

namespace PkmnFoundations.Web.account
{
    public partial class Register : AdminPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            litMessage.Text = "";
            if (!IsPostBack) txtCode.Text = Request.QueryString["code"] ?? "";
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (!AdminHelper.IsUsernameValid(username))
            {
                Fail("Usernames must be 3 to 32 characters long and only use letters, numbers, hyphens and underscores."); return;
            }
            if (txtPassword.Text.Length < AdminHelper.PASSWORD_MIN_LENGTH)
            {
                Fail(String.Format("Passwords must be at least {0} characters long.", AdminHelper.PASSWORD_MIN_LENGTH)); return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                Fail("The passwords don't match."); return;
            }

            switch (AdminHelper.Register(txtCode.Text.Trim(), username, txtPassword.Text))
            {
                case AdminRegisterResults.Success:
                    AdminHelper.Log(username, "Registered", null);
                    phRegister.Visible = false;
                    phDone.Visible = true;
                    break;
                case AdminRegisterResults.UsernameTaken:
                    Fail("This username is already taken.");
                    break;
                default:
                    Fail("This invite code is not valid or has expired.");
                    break;
            }
        }

        private void Fail(string message)
        {
            litMessage.Text = message;
        }
    }
}
