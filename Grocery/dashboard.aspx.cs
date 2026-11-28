using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace Grocery
{
    public partial class dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Logout handling
            if (Request.QueryString["logout"] == "1")
            {
                Session.Clear();
                Session.Abandon();

                string script = @"
                    localStorage.removeItem('currentUser');
                    localStorage.removeItem('rememberUser');
                    window.location.href = 'login.aspx';
                ";

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "logout",
                    script,
                    true
                );

                return;
            }

            // Check whether user is logged in
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            // Calculate current Monday-to-Sunday week range
            DateTime today = DateTime.Today;
            int daysFromMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime currentWeekStart = today.AddDays(-daysFromMonday);
            DateTime nextWeekStart = currentWeekStart.AddDays(7);

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                // 1. Load Logged-in User's FullName from Users table
                string userQuery = @"
                    SELECT FullName
                    FROM Users
                    WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(userQuery, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                    object nameObj = cmd.ExecuteScalar();

                    string fullName = (nameObj != null && nameObj != DBNull.Value && !string.IsNullOrWhiteSpace(nameObj.ToString()))
                        ? nameObj.ToString().Trim()
                        : (Session["FullName"] != null ? Session["FullName"].ToString() : "User");

                    string safeName = HttpUtility.HtmlEncode(fullName);
                    litTopUserName.Text = safeName;
                    litWelcomeName.Text = safeName;
                }

                // 2. Count Grocery Items from SavedGroceryLists saved in the CURRENT week
                int savedGroceryItemsCount = 0;
                int savedListsThisWeek = 0;

                string savedCountQuery = @"
                    SELECT
                        COUNT(DISTINCT SGL.SavedListID) AS SavedListsCount,
                        COUNT(SGLI.SavedListItemID) AS SavedItemsCount
                    FROM SavedGroceryLists SGL
                    LEFT JOIN SavedGroceryListItems SGLI
                        ON SGL.SavedListID = SGLI.SavedListID
                    WHERE SGL.UserID = @UserID
                      AND SGL.SavedAt >= @WeekStart
                      AND SGL.SavedAt < @NextWeekStart";

                using (SqlCommand cmd = new SqlCommand(savedCountQuery, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                    cmd.Parameters.Add("@WeekStart", SqlDbType.DateTime).Value = currentWeekStart;
                    cmd.Parameters.Add("@NextWeekStart", SqlDbType.DateTime).Value = nextWeekStart;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            savedListsThisWeek = dr["SavedListsCount"] != DBNull.Value
                                ? Convert.ToInt32(dr["SavedListsCount"])
                                : 0;

                            savedGroceryItemsCount = dr["SavedItemsCount"] != DBNull.Value
                                ? Convert.ToInt32(dr["SavedItemsCount"])
                                : 0;
                        }
                    }
                }

                litGroceryItemsCount.Text = savedGroceryItemsCount.ToString();

                // 3. Count Meals This Week ONLY if a grocery list has been saved this week
                int mealsThisWeek = 0;

                if (savedListsThisWeek > 0)
                {
                    string weeklyMealsQuery = @"
                        SELECT COUNT(PM.PlanMealID)
                        FROM WeeklyPlans WP
                        INNER JOIN PlanMeals PM
                            ON WP.PlanID = PM.PlanID
                        WHERE WP.UserID = @UserID
                          AND WP.WeekStartDate = @WeekStart";

                    using (SqlCommand cmd = new SqlCommand(weeklyMealsQuery, con))
                    {
                        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                        cmd.Parameters.Add("@WeekStart", SqlDbType.Date).Value = currentWeekStart;
                        mealsThisWeek = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                litMealsThisWeek.Text = mealsThisWeek.ToString();
            }
        }
    }
}