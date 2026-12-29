using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PkmnFoundations.Data;
using PkmnFoundations.Web;

namespace PkmnFoundations.GTS.admin
{
    public partial class Log : AdminPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!AdminHelper.IsModerator(Context)) throw new WebException(403);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            rptLog.DataSource = Database.Instance.ModerationLogGet(200);
            rptLog.DataBind();
        }
    }
}
