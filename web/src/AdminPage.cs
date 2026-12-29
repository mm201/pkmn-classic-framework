using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PkmnFoundations.Web
{
    /// <summary>
    /// Base class for pages with moderation actions on them.
    /// </summary>
    public class AdminPage : System.Web.UI.Page
    {
        private const string FORM_TOKEN_FIELD = "pkmncfFormToken";

        protected override void OnInit(EventArgs e)
        {
            // Prevents other sites from submitting forms on the user's behalf.
            string token = AdminHelper.GetFormToken(Context);
            if (IsPostBack && Request.Form[FORM_TOKEN_FIELD] != token) throw new WebException(403);
            ClientScript.RegisterHiddenField(FORM_TOKEN_FIELD, token);

            base.OnInit(e);
        }

        protected string FormatDate(DateTime? date)
        {
            if (date == null) return "Never";
            return Common.HtmlEncode(((DateTime)date).ToString("f")) + " UTC";
        }
    }
}
