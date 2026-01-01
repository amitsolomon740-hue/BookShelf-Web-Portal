using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyProject.pages
{
    public partial class מפוצלים : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //תינתן גישה לדף רק עבור משתמשים רשומים כולל אדמין
            if (!(bool)Session["loginAdmin"] && !(bool)Session["login"])
            {
                Session["Hack"] = true;
                Response.Redirect("../pages/Home.aspx");
            }
        }
    }
}