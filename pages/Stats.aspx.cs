using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyProject.pages
{
    public partial class Stats : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //אם המשתמש לא אדמין לא תינתן גישה לעמוד זה ויועבר לדף הבית
            if (!(bool)Session["loginAdmin"])
            {
                Session["Hack"] = true;
                Response.Redirect("../pages/Home.aspx");
            }
        }
    }
}