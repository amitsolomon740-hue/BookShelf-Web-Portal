using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyProject.pages
{
    public partial class Home1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //כאשר לא ניתן להגיע לדף מסוים המבקר או המשתמש יועבר לדף הבית ותופיע לו הודעה 
            if ((bool)Session["Hack"]==true)
            {
                ScriptManager.RegisterClientScriptBlock(this,this.GetType(), "alertMessage", "alert('You can not go here')", true);
                Session["Hack"] = false;
            }
        }
    }
}