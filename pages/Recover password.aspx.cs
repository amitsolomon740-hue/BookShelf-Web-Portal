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
    public partial class Recover_password : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                //ספירת המשתמשים כאשר הפרטים שהוכנסו תואמים לפרטים ב Data
                string SQLStr = $"SELECT COUNT (username) FROM tblUsers " +
                    $"WHERE username = '{userName.Value}' AND  question1 = '{question1.Value}' AND  answer1 = '{answer1.Value}' OR  question2 = '{question2.Value}' AND answer2 = '{answer2.Value}'";

                int cnt = (int)GetScalar(SQLStr);
                if (cnt > 0)
                {
                    //עדכון הסיסמה, איפה שהשאלות והתשובות מתואמות ושליחה לדף ה Login
                    SQLStr = $"UPDATE tblUsers SET password = '{newPsw.Value}' " +
                        $"WHERE username = '{userName.Value}' AND  question1 = '{question1.Value}' AND  answer1 = '{answer1.Value}' OR  question2 = '{question2.Value}' AND  answer2 = '{answer2.Value}'";
                    ExecuteNonQuery(SQLStr);
                    div2.InnerHtml = "";
                    Response.Redirect("/pages/Login.aspx");
                }

                else
                {
                    //הודעה שהפרטים שהוכנסו אינם נכונים
                    div2.InnerHtml = "WRONG DATA";
                    div2.Style.Add("color", "red");
                }

            }
        }
        public object GetScalar(string SQLStr)
        {
            // connect to database
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
            SqlConnection con = new SqlConnection(connectionString);

            // build SQL query
            SqlCommand cmd = new SqlCommand(SQLStr, con);

            //query execution
            con.Open();
            object scalar = cmd.ExecuteScalar();
            con.Close();

            return scalar;
        }

        public int ExecuteNonQuery(string SQLStr)
        {
            // connect to database
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
            SqlConnection con = new SqlConnection(connectionString);

            // build SQL query
            SqlCommand cmd = new SqlCommand(SQLStr, con);

            //query execution
            con.Open();
            int n = cmd.ExecuteNonQuery();
            con.Close();

            return n;
        }
    }
}
      