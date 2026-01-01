using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services.Description;

namespace MyProject.pages
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //אם המשתמש לא אדמין לא תינתן גישה לעמוד זה ויועבר לדף הבית
            if (!(bool)Session["loginAdmin"])
            {
                Session["Hack"] = true;
                Response.Redirect("../pages/Home.aspx");
            }
            //בנייה והצגת הטבלה
            if (!IsPostBack)
            {
                string SQLStr = "SELECT * from tblUsers";
                DataSet ds = RetrieveUsersTable(SQLStr);
                DataTable dt = ds.Tables[0];
                string table = BuildUsersTable(dt);
                tableDiv.InnerHtml = table;

            }
        }

        /// <summary>
        /// retrieve users table
        /// </summary>
        /// <param name="SQLStr"></param>
        /// <returns> ds </returns>
        public DataSet RetrieveUsersTable(string SQLStr)
        {
            // connect to DataBase
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
            SqlConnection con = new SqlConnection(connectionString);

            //Build SQL Query
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = SQLStr;
            cmd.Connection = con;
            //SqlCOmmad cmd = new SqlCommand(SQLStr, con);

            //Build DataAdapter
            SqlDataAdapter ad = new SqlDataAdapter(cmd);

            //Build DataSet to store the data
            DataSet ds = new DataSet();

            //Get data from DataBase into the DataSet
            //con.Open();
            ad.Fill(ds, "users");
            //con.close();

            return ds;
        }


        // <summary>
        // build the users table.
        // </summary>
        // <param name = "dt" ></ param >
        // < returns ></ returns >
        public string BuildUsersTable(DataTable dt)
        {
            int rowNumber = 0;
            string str = "<table class= 'usersTable' align= 'center'>";
            str += "<tr>";
            str += "<td> </td>";
            foreach (DataColumn column in dt.Columns)
            {
                str += "<td>" + column.ColumnName + "</td>";
            }

            foreach (DataRow row in dt.Rows)
            {
                str += "<tr>";
                str += "<td>" + CreateRadioBth(row["userId"].ToString()) + "</td>";
                foreach (DataColumn column in dt.Columns)
                {
                    if (column.ColumnName == "admin")
                    {
                        if (dt.Rows[rowNumber]["admin"].ToString() == "True") str += "<td>Admin</td>";
                        else str += "<td>User</td>";
                    }
                    else
                        str += "<td>" + row[column] + "</td>";
                }
                str += "</tr>";
                rowNumber++;
            }
            str += "</tr>";
            str += "</Table>";
            return str;
        }

        public string CreateRadioBth (string id)
        {
            return $"<input type='checkbox' name='chk{id}' id='chk{id}' runat='server' />";
        }

        /// <summary>
        /// כפתור מחיקה
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Delete (object sender, EventArgs e)
        {
            //התחברות למסד נתונים
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
            SqlConnection con = new SqlConnection(connectionString);

            //טעינת הנתונים
            string SQLStr = "SELECT * FROM tblUsers";
            SqlCommand cmd = new SqlCommand(SQLStr, con);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adapter.Fill(ds, "tblUsers");

            //מחיקת שורות שנבחרו מתוך הדאטה סט
            for(int i=1; i< Request.Form.Count; i++)
            {
                if (Request.Form.AllKeys[i].Contains("chk"))
                {
                    int userId = int.Parse(Request.Form.AllKeys[i].Remove(0, 3));
                    DataRow[] dr = ds.Tables["tblUsers"].Select($"userId={userId}");
                    dr[0].Delete();
                }
            }

            //עדכון הדאטה סט בבסיס הנתונים
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            adapter.UpdateCommand = builder.GetDeleteCommand();
            adapter.Update(ds, "tblUsers");

            //הדפסת הטבלה המעודכנת 
            string table = BuildUsersTable(ds.Tables["tblUsers"]);
            tableDiv.InnerHtml = table;
        }

        /// <summary>
        /// איתור השורה שנבחרה, שמירת המפתח ב Session
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Edit (object sender, EventArgs e)
        {
            //סופר ועובר לאורך כל השדות בטופס
            for (int i = 1; i < Request.Form.Count; i++)
            {
                //אם לא נבחרה עמודה שלחצו עליה תודפס הודעה מתאימה
                if (Request.Form.AllKeys[i].Contains("chk"))
                {
                    Session["userToUpdate"] = int.Parse(Request.Form.AllKeys[i].Remove(0, 3));
                    Response.Redirect("/pages/EditUser.aspx");
                }
            }
            tableDiv.InnerHtml = "No user was Selected";
        }

        /// <summary>
        /// כפתור סינון
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Click_Filter (object sender, EventArgs e)
        {
            //build sql string
            string SQLStr = BuildSQLStr(Request.Form["filter"]);
            //build dataset with the retrieveUsers.
            DataSet ds = RetrieveUsersTable(SQLStr);
            //build the table.
            string table = BuildUsersTable(ds.Tables[0]);
            //put the table in htm.
            tableDiv.InnerHtml = table;
        }

        /// <summary>
        /// build sql string.
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string BuildSQLStr (string str)
        {
            //if there is no string that entered print all the table.
            if(str.Length==0)
            {
                return "SELECT * FROM tblUsers ";
            }
            //else build a new sql string according to the letters that were entered.
            string SQLStr = $"SELECT* FROM tblUsers " + $"WHERE firstName LIKE '%{str}%' OR lastName LIKE '%{str}%' ";
            return SQLStr;
        }

        /// <summary>
        /// כפתור מיון
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Click_Sort(object sender, EventArgs e)
        {
            //buils sql string.
            string SQLStr = BuildSQLStr(Columns.Value, Request.Form["order"]);
            //build dataset with the retrieveUsersTable.
            DataSet ds = RetrieveUsersTable(SQLStr);
            //build the table.
            string table = BuildUsersTable(ds.Tables[0]);
            //put the table in html.
            tableDiv.InnerHtml = table;
        }

        /// <summary>
        /// build sql string.
        /// </summary>
        /// <param name="column"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public string BuildSQLStr(string column, string order)
        {
            //build sql stirng, select all from tblUsers ordered by column and order(=asc/desc)
            string SQLStr = $"SELECT * FROM tblUsers " +
                $"ORDER BY {column} {order}";
            return SQLStr;
        }

    }
}