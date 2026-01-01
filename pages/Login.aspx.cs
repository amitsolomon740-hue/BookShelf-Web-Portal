using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyProject.pages
{
    public partial class Login : System.Web.UI.Page
    {
        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if(IsPostBack)
        //    {
        //        string SQLStr = $"SELECT * FROM tblUsers " +
        //            $"WHERE userName= '{Request}"
        //    }
        //    if (IsPostBack)
        //    {
        //        if (Request.Form["userName"] == "amit" && Request.Form["password"] == "Amit1234#")
        //        {
        //            Application["LoginUsersCurrently"] = (int)Application["LoginUsersCurrently"] + 1;
        //            Application["numLogin"] = (int)Application["numLogin"] + 1;
        //            Session["userName"] = Request.Form["userName"];
        //            Session["loginAdmin"] = true;
        //            //div2.InnerHtml = "welcome " + Request.Form["userName"];
        //            //div2.Style.Add("color", "green");
        //            div2.InnerHtml = " ";
        //            Response.Redirect("/Pages/Home.aspx");
        //        }
        //        if (Request.Form["userName"] == "hadar" && Request.Form["password"] == "Hadar1234#")
        //        {
        //            Application["LoginUsersCurrently"] = (int)Application["LoginUsersCurrently"] + 1;
        //            Application["numLogin"] = (int)Application["numLogin"] + 1;
        //            Session["userName"] = Request.Form["userName"];
        //            Session["loginAdmin"] = true;
        //            //div2.InnerHtml = "welcome " + Request.Form["userName"];
        //            //div2.Style.Add("color", "green");
        //            div2.InnerHtml = " ";
        //            Response.Redirect("/Pages/Home.aspx");
        //        }
        //        else if (Request.Form["userName"] == "yosi" && Request.Form["password"] == "Yosi1234#")
        //        {
        //            Application["LoginUsersCurrently"] = (int)Application["LoginUsersCurrently"] + 1;
        //            Application["numLogin"] = (int)Application["numLogin"] + 1;
        //            Session["userName"] = Request.Form["userName"];
        //            Session["Login"] = true;
        //            //div2.InnerHtml = "welcome " + Request.Form["userName"];
        //            //div2.Style.Add("color", "green");
        //            div2.InnerHtml = " ";
        //            Response.Redirect("/Pages/Home.aspx");
        //        }
        //        else if (Request.Form["userName"] == "yoram" && Request.Form["password"] == "Yoram1234#")
        //        {
        //            Application["LoginUsersCurrently"] = (int)Application["LoginUsersCurrently"] + 1;
        //            Application["numLogin"] = (int)Application["numLogin"] + 1;
        //            Session["userName"] = Request.Form["userName"];
        //            Session["Login"] = true;
        //            div2.InnerHtml = " ";
        //            Response.Redirect("/Pages/Home.aspx");
        //        }         
        //        else if (Request.Form["userName"] == "sahar" && Request.Form["password"] == "Sahar1234#")
        //        {
        //            Application["LoginUsersCurrently"] = (int)Application["LoginUsersCurrently"] + 1;
        //            Application["numLogin"] = (int)Application["numLogin"] + 1;
        //            Session["userName"] = Request.Form["userName"];
        //            Session["Login"] = true;
        //            div2.InnerHtml = " ";
        //            Response.Redirect("/Pages/Home.aspx");
        //        }
        //        else
        //        {
        //            Session["userName"] = "visitor";
        //            Session["login"] = false;
        //            div2.InnerHtml = "Unknown user name or password";
        //            //div2.InnerHtml = "Unknown User";
        //            //div2.Style.Add("color", "red");
        //        }
        //    }
        //}
        //    protected void Page_Load(object sender, EventArgs e)
        //    {
        //        if (IsPostBack)
        //        {
        //            string SQLStr = $"SELECT * FROM tblUsers " +
        //                $"WHERE userName='{Request.Form["userName"]}' AND password = '{Request.Form["password"]}'";
        //            DataSet ds = RetrieveUsersTable(SQLStr);
        //            if (ds.Tables[0].Rows.Count > 0)
        //            {
        //                Session["userName"] = Request.Form["userName"];
        //                Session["Login"] = true;
        //                Session["loginAdmin"] = ds.Tables[0].Rows[0]["admin"];
        //                div2.InnerHtml = "";
        //                Response.Redirect("/Pages/Home.aspx");
        //            }
        //            else
        //            {
        //                Session["userName"] = "Visitor";
        //                Session["Login"] = false;
        //                Session["loginAdmin"] = false;
        //                div2.InnerHtml = "Unknown user name or password";
        //            }
        //        }
        //    }

        //    public DataSet RetrieveUsersTable(string SQLStr)
        //    {

        //        DataSet ds = new DataSet();
        //        // התחברות למסד הנתונים
        //        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
        //        SqlConnection con = new SqlConnection(connectionString);

        //        // בניית פקודת SQL
        //        SqlCommand cmd = new SqlCommand();

        //        cmd.CommandText = SQLStr;
        //        cmd.Connection = con;

        //        // טעינת הנתונים
        //        con.Open();
        //        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //        da.Fill(ds, "users");
        //        con.Close();

        //        return ds;


        //    }
        protected void Page_Load(object sender, EventArgs e)
        {
            if(IsPostBack)
            {
                string SQL = $"SELECT admin FROM tblUsers " +
                    $"WHERE userName='{Request.Form["userName"]}' AND password = '{Request.Form["password"]}'";

                object scalar = GetScalar(SQL); // Admin מחזיר רק את הערך של

                if(scalar!=null)
                {
                    Session["userName"] = Request.Form["userName"];
                    Session["Login"] = true;
                    Session["loginAdmin"] = (bool)scalar;
                    div2.InnerHtml = "Admin: " + Session["loginAdmin"].ToString();
                    Application["numLogin"]= (int)Application["numLogin"]+1;
                    //שינוי הסטטיסטיקה לאחר שהאורח התחבר
                    Application["LoginUsersCurrently"] = (int)Application["LoginUsersCurrently"] + 1;
                    Application["LoginUnUsersCurrently"] = (int)Application["LoginUnUsersCurrently"] - 1;
                    Response.Redirect("/Pages/Home.aspx");
                }
                else
                {
                    Session["userName"] = "Visitor";
                    Session["Login"] = false;
                    Session["loginAdmin"] = false;
                    div2.InnerHtml = "Unknown user name or password";
                    Session["LoginTry"]=(int)Session["LoginTry"]+1;
                }
                //אפשרות של 5 נסיונות כניסה לפני העברה לדף הירשמות
                if((int)Session["LoginTry"]>=5)
                    Response.Redirect("/Pages/Recover password.aspx");
            }
        }
        /// <summary>
        /// מחזירה את השדה הראשון שמתקבל מהשאילתה
        /// </summary>
        /// <param name="SQL"></param>
        /// <returns></returns>
        public object GetScalar(string SQL)
        {
            // התחברות למסד הנתונים
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
            SqlConnection con = new SqlConnection(connectionString);

            // בניית פקודת SQL
            SqlCommand cmd = new SqlCommand(SQL, con);

            // ביצוע השאילתא
            con.Open();
            object scalar = cmd.ExecuteScalar();
            con.Close();

            return scalar;
        }
    }
}