using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyProject.pages
{
    public partial class Home : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //פתיחה וחסימה של דפים בהתאם לכניסה והירשמות לאתר
            if (!(bool)Session["Login"])
            {
                bar5.Style.Add("display", "none");
                bar6.Style.Add("display", "none");
                editbutton.Style.Add("display", "none");
            }
            //פתיחת דפי הסטטיסטיקה וטבלת המשתמשים לאדמין
            if (!(bool)Session["loginAdmin"])
            {
                bar7.Style.Add("display", "none");
                bar8.Style.Add("display", "none");
            }
            else
            {
                bar7.Style.Add("display", "block");
                bar8.Style.Add("display", "block");
                bar5.Style.Add("display", "block");
                bar6.Style.Add("display", "block");
                editbutton.Style.Add("display", "block");
            }
        }
        protected void logoutbutton_ServerClick(object sender, EventArgs e)
        {
            Session["Login"] = false;
            Session["loginAdmin"] = false;
            Application["LoginUsersCurrently"] = (int)Application["LoginUsersCurrently"] + 1;
            //if ((bool)Session["Login"] == true)
            //{
            //    Application["LoginUsersCurrently"] = (int)Application["LoginUsersCurrently"] - 1;
            //}
            Session["userName"] = "Visitor";
            Response.Redirect("../pages/Home.aspx");
        }
        public void Edit(object sender, EventArgs e)
        {
            Response.Redirect("/pages/editNotAdmin.aspx");
        }
    }
}