using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace Grocery
{
    public partial class admin_grocery : System.Web.UI.Page
    {
        public class SavedItemDto
        {
            public string name { get; set; }
            public string category { get; set; }
            public decimal quantity { get; set; }
            public string unit { get; set; }
            public string date { get; set; }
            public string meals { get; set; }
        }

        public class UserGroceryGroupDto
        {
            public int userId { get; set; }
            public string userName { get; set; }
            public string userEmail { get; set; }
            public List<SavedItemDto> items { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSavedGroceries();
            }
        }

        private void LoadSavedGroceries()
        {
            var groupsMap = new Dictionary<int, UserGroceryGroupDto>();

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            U.UserID,
                            U.FullName,
                            U.Email,
                            SGL.SavedAt,
                            SGLI.ItemName,
                            SGLI.Quantity,
                            SGLI.Unit,
                            SGLI.Category,
                            SGLI.MealNames
                        FROM SavedGroceryLists SGL
                        INNER JOIN Users U
                            ON SGL.UserID = U.UserID
                        INNER JOIN SavedGroceryListItems SGLI
                            ON SGL.SavedListID = SGLI.SavedListID
                        ORDER BY SGL.SavedAt DESC, SGLI.SavedListItemID ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int userId = Convert.ToInt32(reader["UserID"]);

                            if (!groupsMap.ContainsKey(userId))
                            {
                                groupsMap[userId] = new UserGroceryGroupDto
                                {
                                    userId = userId,
                                    userName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString().Trim() : "User",
                                    userEmail = reader["Email"] != DBNull.Value ? reader["Email"].ToString().Trim() : "",
                                    items = new List<SavedItemDto>()
                                };
                            }

                            string formattedDate = "-";
                            if (reader["SavedAt"] != DBNull.Value)
                            {
                                DateTime savedAt = Convert.ToDateTime(reader["SavedAt"]);
                                formattedDate = savedAt.ToString("dd MMM yyyy");
                            }

                            groupsMap[userId].items.Add(new SavedItemDto
                            {
                                name = reader["ItemName"] != DBNull.Value ? reader["ItemName"].ToString().Trim() : "",
                                category = reader["Category"] != DBNull.Value && !string.IsNullOrWhiteSpace(reader["Category"].ToString())
                                    ? reader["Category"].ToString().Trim()
                                    : "Other",
                                quantity = reader["Quantity"] != DBNull.Value ? Convert.ToDecimal(reader["Quantity"]) : 0m,
                                unit = reader["Unit"] != DBNull.Value ? reader["Unit"].ToString().Trim() : "",
                                date = formattedDate,
                                meals = reader["MealNames"] != DBNull.Value ? reader["MealNames"].ToString().Trim() : ""
                            });
                        }
                    }
                }

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                hfSavedGroceryJson.Value = serializer.Serialize(groupsMap.Values.ToList());
            }
            catch (Exception ex)
            {
                hfSavedGroceryJson.Value = "[]";
                string safeMsg = ("Unable to load saved grocery items.\n\n" + ex.Message)
                    .Replace("\\", "\\\\")
                    .Replace("'", "\\'")
                    .Replace("\r", "")
                    .Replace("\n", "\\n");

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "loadSavedGroceryErr",
                    "alert('" + safeMsg + "');",
                    true
                );
            }
        }
    }
}