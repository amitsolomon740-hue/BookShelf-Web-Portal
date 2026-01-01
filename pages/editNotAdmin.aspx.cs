using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyProject.pages
{
    public partial class editNotAdmin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)//משיכת פרטי המשתמש מבסיס הנתונים
            {
                //התחברות למסד נתונים
                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
                SqlConnection con = new SqlConnection(connectionString);

                //בניית פקודת SQL
                string SQLStr = $"SELECT * FROM tblUsers WHERE username= '{Session["userName"]}'";
                SqlCommand cmd = new SqlCommand(SQLStr, con);

                //יצירת DataSet
                DataSet ds = new DataSet();

                //טעינת הנתונים
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds, "users");
                DataRow dr = ds.Tables["users"].Rows[0];

                //מילוי השדות בטופס
                firstName.Value = dr["firstName"].ToString();
                lastName.Value = dr["lastName"].ToString();
                userName.Value = dr["userName"].ToString();
                password.Value = dr["password"].ToString();
                // update gender radio input
                string gen = dr["gender"].ToString().Replace(" ", "");
                if (gen.Equals("female")) female.Checked = true;
                else if (gen.Equals("male")) male.Checked = true;
                else other.Checked = true;
                city.Value = dr["city"].ToString();
                birthday.Value = dr["birthday"].ToString();
                if (!dr.IsNull("birthday"))
                {
                    birthday.Value = ((DateTime)dr["birthday"]).ToString("yyyy-MM-dd");
                }
                phoneNumber.Value = dr["tel"].ToString();
                emailAddress.Value = dr["email"].ToString();
                question1.Value = dr["question1"].ToString();
                answer1.Value = dr["answer1"].ToString();
                question2.Value = dr["question2"].ToString();
                answer2.Value = dr["answer2"].ToString();
            }
        }
        public void updateUsers(object sender, EventArgs e)
        {
            //בדיקה אם קיים שם משתמש
            string SQL = $"SELECT COUNT (admin) FROM tblUsers " + $"WHERE username='{userName.Value}'";

            int count = (int)GetScalar(SQL);
            if (count > 0 && (string)Session["userName"] != userName.Value)
            {
                div2.InnerHtml = "User Name is taken";
            }
            else
            {
                //התחברות למסד נתונים
                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
                SqlConnection con = new SqlConnection(connectionString);

                //בניית פקודת SQL
                string SQLStr = $"SELECT * FROM tblUsers Where username= '{Session["userName"]}'";
                SqlCommand cmd = new SqlCommand(SQLStr, con);

                //טעינת הנתונים לתוך DataSet
                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds, "users");

                //בניית השורה להוספה
                DataRow dr = ds.Tables["users"].Rows[0];
                dr["firstName"] = firstName.Value;
                dr["lastName"] = lastName.Value;
                dr["userName"] = userName.Value;
                dr["password"] = password.Value;
                dr["city"] = city.Value;
                if (female.Checked)
                    dr["gender"] = "female";
                else if (male.Checked)
                    dr["gender"] = "male";
                else dr["gender"] = "other";
                dr["city"] = city.Value;
                dr["birthday"] = DateTime.Parse(birthday.Value);
                dr["tel"] = phoneNumber.Value;
                dr["email"] = emailAddress.Value;
                dr["question1"] = question1.Value;
                dr["answer1"] = answer1.Value;
                dr["question2"] = question2.Value;
                dr["answer2"] = answer2.Value;

                //עדכון הדאטה סט בבסיס הנתונים
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                adapter.UpdateCommand = builder.GetUpdateCommand();
                adapter.Update(ds, "users");

                Session["userName"] = dr["userName"];
                Response.Redirect("/pages/Home.aspx");
            }
        }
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