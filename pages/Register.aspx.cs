using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyProject.pages
{
    public partial class Register : System.Web.UI.Page
    {
        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if (IsPostBack)
        //    {
        //        //התחברות למסד הנתונים 
        //        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
        //        SqlConnection con = new SqlConnection(connectionString);

        //        // בניית פקודה SQL
        //        string SQLStr = $"SELECT * FROM tblUsers WHERE 0=1";
        //        SqlCommand cmd = new SqlCommand(SQLStr, con);

        //        //בניית DataSet
        //        DataSet ds = new DataSet();

        //        //טעינת הנתונים
        //        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
        //        adapter.Fill(ds, "tblUsers");

        //        //בניית השורה להוספה 

        //        // בניית השורה להוספה
        //        DataRow dr = ds.Tables["tblUsers"].NewRow();
        //        dr["firstName"] = Request.Form["first Name"];
        //        dr["lastName"] = Request.Form["last Name"];
        //        dr["userName"] = Request.Form["userName"];
        //        dr["password"] = Request.Form["password"];
        //        if (Request.Form["male"] != null)
        //        {
        //            dr["gender"] = Request.Form["gender"];
        //        }
        //        else if (Request.Form["female"] != null)
        //        {
        //            dr["gender"] = Request.Form["gender"];
        //        }
        //        else if (Request.Form["other"] != null)
        //        {
        //            dr["gender"] = Request.Form["gender"];
        //        }
        //        dr["city"] = Request.Form["city"];
        //        dr["birthday"] = Request.Form["birthday"];
        //        dr["tel"] = Request.Form["phone number"];
        //        dr["email"] = Request.Form["email address"];
        //        dr["admin"] = false;
        //        dr["question1"] = Request.Form["question1"];
        //        dr["answer1"] = Request.Form["answer1"];
        //        dr["question2"] = Request.Form["question2"];
        //        dr["answer2"] = Request.Form["answer2"];
        //        ds.Tables["tblUsers"].Rows.Add(dr);

        //        // עדכון הדאטה סט בבסיס הנתונים
        //        SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
        //        adapter.UpdateCommand = builder.GetInsertCommand();
        //        adapter.Update(ds, "tblUsers");

        //        Response.Redirect("../pages/Home.aspx");

        //    }
        //}
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                //בדיקה אם קיים שם משתמש
                string SQL = $"SELECT COUNT (admin) FROM tblUsers " +
                    $"WHERE username= '{Request.Form["userName"]}'";

                int count = (int)GetScalar(SQL);
                if (count > 0)
                {
                    div2.InnerHtml = "User Name is taken";
                }
                else
                { //בניית השורה להוספה

                    SQL = $"INSERT INTO tblUsers (firstName,lastName,username,password,city,birthday,tel,email,admin,question1,answer1,question2,answer2) " +
                       $"VALUES ('{Request.Form["first name"]}','{Request.Form["last name"]}'," +
                       $"'{Request.Form["userName"]}','{Request.Form["password"]}'," +
                       $"'{Request.Form["city"]}'," +
                       $"'{Request.Form["birthday"]}','{Request.Form["phone number"]}'," +
                       $"'{Request.Form["email address"]}','false'," +
                       $"'{Request.Form["question1"]}'," +
                       $"'{Request.Form["answer1"]}','{Request.Form["question2"]}'," +
                       $"'{Request.Form["answer2"]}')";
                    Session["userName"] = Request.Form["userName"];
                    Session["Login"] = true;
                    Session["loginAdmin"] = false;


                    ExecuteNonQuery(SQL);
                    Response.Redirect("/Pages/Home.aspx");
                }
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

        /// <summary>
        /// הוספת רשומה
        /// </summary>
        /// <param name="SQL"></param>
        /// <returns></returns>
        public object ExecuteNonQuery(string SQL)
        {
            // התחברות למסד הנתונים
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
            SqlConnection con = new SqlConnection(connectionString);

            // בניית פקודת SQL
            SqlCommand cmd = new SqlCommand(SQL, con);

            // ביצוע השאילתא
            con.Open();
            int n = cmd.ExecuteNonQuery();
            con.Close();

            return n;
        }
    }
}