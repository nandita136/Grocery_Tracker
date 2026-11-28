using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Grocery
{
    public partial class admin_dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardStats();
                LoadRecentRequests();
                LoadRecentUsers();
            }
        }

        // =========================================
        // 1. LOAD KPI COUNTS FROM SQL SERVER
        // =========================================
        private void LoadDashboardStats()
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                // Total Users (exclude Admin accounts if Role column exists)
                bool hasRoleCol = ColumnExists(con, "Users", "Role");
                string userCountQuery = hasRoleCol
                    ? "SELECT COUNT(*) FROM Users WHERE LOWER(ISNULL(Role, 'user')) <> 'admin'"
                    : "SELECT COUNT(*) FROM Users";

                using (SqlCommand cmd = new SqlCommand(userCountQuery, con))
                {
                    litTotalUsers.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }

                // Total Meals
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Meals", con))
                {
                    litTotalMeals.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }

                // Total Grocery Items from SavedGroceryListItems
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM SavedGroceryListItems", con))
                {
                    litTotalGrocery.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }

                // Pending Special Meal Requests
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM SpecialMealRequests WHERE Status = 'Pending'", con))
                {
                    litPendingRequests.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }
            }
        }

        // =========================================
        // 2. LOAD RECENT SPECIAL MEAL REQUESTS
        // =========================================
        private void LoadRecentRequests()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT TOP 5
                        ISNULL(U.FullName, 'User') AS UserName,
                        R.Occasion,
                        CASE WHEN R.Status = 'Approved' THEN 'Accepted' ELSE R.Status END AS Status
                    FROM SpecialMealRequests R
                    LEFT JOIN Users U ON R.UserID = U.UserID
                    ORDER BY R.RequestDate DESC, R.RequestID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            rptRecentRequests.DataSource = dt;
            rptRecentRequests.DataBind();
            phNoRecentRequests.Visible = dt.Rows.Count == 0;
        }

        // =========================================
        // 3. LOAD RECENT REGISTERED USERS
        // =========================================
        private void LoadRecentUsers()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("FullName", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("JoinedDate", typeof(string));

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                bool hasRoleCol = ColumnExists(con, "Users", "Role");
                string dateCol = null;

                if (ColumnExists(con, "Users", "CreatedAt"))
                    dateCol = "CreatedAt";
                else if (ColumnExists(con, "Users", "CreatedDate"))
                    dateCol = "CreatedDate";
                else if (ColumnExists(con, "Users", "JoinedDate"))
                    dateCol = "JoinedDate";
                else if (ColumnExists(con, "Users", "RegisteredDate"))
                    dateCol = "RegisteredDate";

                string selectDate = dateCol != null ? dateCol : "NULL";
                string whereClause = hasRoleCol ? "WHERE LOWER(ISNULL(Role, 'user')) <> 'admin'" : "";

                string query = $@"
                    SELECT TOP 5
                        FullName,
                        Email,
                        {selectDate} AS RawDate
                    FROM Users
                    {whereClause}
                    ORDER BY UserID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string joined = "-";
                        if (reader["RawDate"] != DBNull.Value)
                        {
                            DateTime parsedDate;
                            if (DateTime.TryParse(reader["RawDate"].ToString(), out parsedDate))
                            {
                                joined = parsedDate.ToString("dd MMM yyyy");
                            }
                        }

                        dt.Rows.Add(
                            reader["FullName"] != DBNull.Value ? reader["FullName"].ToString().Trim() : "User",
                            reader["Email"] != DBNull.Value ? reader["Email"].ToString().Trim() : "",
                            joined
                        );
                    }
                }
            }

            rptRecentUsers.DataSource = dt;
            rptRecentUsers.DataBind();
            phNoRecentUsers.Visible = dt.Rows.Count == 0;
        }

        private bool ColumnExists(SqlConnection con, string tableName, string columnName)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = @TableName
                  AND COLUMN_NAME = @ColumnName";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@TableName", SqlDbType.VarChar, 128).Value = tableName;
                cmd.Parameters.Add("@ColumnName", SqlDbType.VarChar, 128).Value = columnName;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool TableExists(SqlConnection con, string tableName)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_NAME = @TableName";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@TableName", SqlDbType.VarChar, 128).Value = tableName;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}