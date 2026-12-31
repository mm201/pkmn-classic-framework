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

        /// <summary>
        /// Asks for confirmation if other trainers use the same consoles. The
        /// user confirms by pressing the button a second time.
        /// </summary>
        /// <returns>The question to show, or null if it's fine to go ahead</returns>
        protected string ConfirmConsoles(byte[][] consoles, int pid, string button)
        {
            int others = AdminHelper.CountOtherTrainers(consoles, pid);
            if (others == 0 || Convert.ToString(ViewState["ConfirmedPid"]) == pid.ToString())
            {
                ViewState["ConfirmedPid"] = null;
                return null;
            }

            ViewState["ConfirmedPid"] = pid.ToString();
            return String.Format("This console is also used by {0} other trainer{1}, who would be included. " +
                "Emulators often share the same one. Press {2} again to go ahead.", others, others == 1 ? "" : "s", button);
        }

        protected string FormatDate(DateTime? date)
        {
            if (date == null) return "Never";
            return Common.HtmlEncode(((DateTime)date).ToString("f")) + " UTC";
        }
    }
}
