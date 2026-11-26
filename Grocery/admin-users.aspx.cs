
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Grocery
{
    public partial class admin_users : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("FullName");
            dt.Columns.Add("Email");
            dt.Columns.Add("Role");
            dt.Columns.Add("Joined");

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT UserID, FullName, Email, CreatedAt
                                 FROM Users
                                 ORDER BY UserID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DataRow row = dt.NewRow();

                            row["FullName"] = reader["FullName"].ToString();
                            row["Email"] = reader["Email"].ToString();
                            row["Role"] = "user";

                            if (reader["CreatedAt"] != DBNull.Value)
                            {
                                DateTime joinedDate =
                                    Convert.ToDateTime(reader["CreatedAt"]);

                                row["Joined"] = joinedDate.ToString("dd MMM yyyy");
                            }
                            else
                            {
                                row["Joined"] = "-";
                            }

                            dt.Rows.Add(row);
                        }
                    }
                }
            }

            rptUsers.DataSource = dt;
            rptUsers.DataBind();
        }
    }
}
