using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace MyProject
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            Application["numVisitorsCurrently"] = 0;
            Application["numVisitors"] = 0;
            Application["numLogin"] = 0;
            Application["LoginUsersCurrently"] = 0;
            Application["LoginUnUsersCurrently"] = 0;
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Application["numVisitorsCurrently"] = (int)Application["numVisitorsCurrently"] + 1;
            Application["numVisitors"] = (int)Application["numVisitors"] + 1;
            Application["LoginUnUsersCurrently"] = (int)Application["LoginUnUsersCurrently"] + 1;

            Session["userName"] = "Visitor";
            Session["Login"] = false;
            Session["loginAdmin"] = false;
            Session["Hack"] = false;

            Session["LoginTry"] = 0;
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {
            Application["numVisitorsCurrently"] = (int)Application["numVisitorsCurrently"] - 1;
            if ((bool)Session["Login"] ==true)
            {
                Application["LoginUsersCurrently"] = (int)Application["LoginUsersCurrently"] - 1;
            }
            //if ((bool)Session["Login"] == true)
            //{
            //    Application["LoginUnUsersCurrently"] = (int)Application["LoginUnUsersCurrently"] - 1;
            //}
            Session["Hack"] = false;
        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}