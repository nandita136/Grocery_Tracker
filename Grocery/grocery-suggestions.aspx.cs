using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.Script.Serialization;

namespace Grocery
{
    public partial class grocery_suggestions : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadSuggestions();
            }
        }

        private void LoadSuggestions()
        {
            int userID = Convert.ToInt32(Session["UserID"]);
            int planID;

            DataTable dt = GetSuggestionsDataTable(userID, out planID);

            List<Dictionary<string, object>> suggestions =
                new List<Dictionary<string, object>>();

            foreach (DataRow row in dt.Rows)
            {
                Dictionary<string, object> item =
                    new Dictionary<string, object>();

                item["IngredientName"] = row["IngredientName"].ToString();
                item["Quantity"] = Convert.ToDecimal(row["Quantity"]);
                item["Unit"] = row["Unit"].ToString();
                item["Category"] = row["Category"].ToString();
                item["MealNames"] = row["MealNames"].ToString();

                suggestions.Add(item);
            }

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            string json = serializer.Serialize(suggestions);

            string script =
                "window.databaseSuggestions = " + json + ";";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "loadDatabaseSuggestions",
                script,
                true
            );
        }

        private DataTable GetSuggestionsDataTable(
            int userID,
            out int planID)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("IngredientName", typeof(string));
            dt.Columns.Add("Quantity", typeof(decimal));
            dt.Columns.Add("Unit", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("MealNames", typeof(string));

            planID = 0;

            // Get latest valid meal plan for the current user.
            string latestPlanQuery = @"
                SELECT TOP 1 WP.PlanID
                FROM WeeklyPlans WP
                WHERE WP.UserID = @UserID
                  AND EXISTS
                  (
                      SELECT 1
                      FROM PlanMeals PM
                      WHERE PM.PlanID = WP.PlanID
                  )
                ORDER BY WP.WeekStartDate DESC, WP.PlanID DESC";

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlCommand cmd =
                    new SqlCommand(latestPlanQuery, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value =
                        userID;

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        planID = Convert.ToInt32(result);
                    }
                }
            }

            if (planID > 0)
            {
                Session["SuggestionsPlanID"] = planID;
            }
            else
            {
                Session.Remove("SuggestionsPlanID");
                return dt;
            }

            string query = @"
                SELECT
                    MI.IngredientName,
                    MI.Quantity,
                    MI.Unit,
                    MI.IngredientCategory,
                    M.MealName,
                    WP.NumberOfMembers,
                    M.BaseServing
                FROM WeeklyPlans WP
                INNER JOIN PlanMeals PM
                    ON WP.PlanID = PM.PlanID
                INNER JOIN Meals M
                    ON PM.MealID = M.MealID
                INNER JOIN MealIngredients MI
                    ON M.MealID = MI.MealID
                WHERE WP.UserID = @UserID
                  AND WP.PlanID = @PlanID
                ORDER BY MI.IngredientName";

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value =
                        userID;

                    cmd.Parameters.Add("@PlanID", SqlDbType.Int).Value =
                        planID;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string ingredientName =
                                Convert.ToString(
                                    reader["IngredientName"]).Trim();

                            string unit =
                                Convert.ToString(reader["Unit"]).Trim();

                            string category =
                                Convert.ToString(
                                    reader["IngredientCategory"]).Trim();

                            string mealName =
                                Convert.ToString(reader["MealName"]).Trim();

                            int people =
                                reader["NumberOfMembers"] == DBNull.Value
                                ? 1
                                : Convert.ToInt32(
                                    reader["NumberOfMembers"]);

                            int baseServing =
                                reader["BaseServing"] == DBNull.Value
                                ? 1
                                : Convert.ToInt32(
                                    reader["BaseServing"]);

                            decimal baseQuantity =
                                reader["Quantity"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(
                                    reader["Quantity"]);

                            if (people <= 0)
                                people = 1;

                            if (baseServing <= 0)
                                baseServing = 1;

                            decimal scaledQuantity =
                                (baseQuantity * people) / baseServing;

                            DataRow existingRow = null;

                            foreach (DataRow row in dt.Rows)
                            {
                                if (
                                    string.Equals(
                                        Convert.ToString(
                                            row["IngredientName"]),
                                        ingredientName,
                                        StringComparison.OrdinalIgnoreCase
                                    )
                                    &&
                                    string.Equals(
                                        Convert.ToString(row["Unit"]),
                                        unit,
                                        StringComparison.OrdinalIgnoreCase
                                    )
                                )
                                {
                                    existingRow = row;
                                    break;
                                }
                            }

                            // Merge duplicate ingredients.
                            if (existingRow != null)
                            {
                                existingRow["Quantity"] =
                                    Convert.ToDecimal(
                                        existingRow["Quantity"])
                                    + scaledQuantity;

                                string oldMeals =
                                    Convert.ToString(
                                        existingRow["MealNames"]);

                                List<string> mealList =
                                    new List<string>();

                                if (!string.IsNullOrWhiteSpace(oldMeals))
                                {
                                    foreach (string name in oldMeals.Split(
                                        new string[] { ", " },
                                        StringSplitOptions.RemoveEmptyEntries))
                                    {
                                        string trimmed = name.Trim();

                                        if (!string.IsNullOrWhiteSpace(trimmed)
                                            &&
                                            !mealList.Any(x =>
                                                string.Equals(
                                                    x,
                                                    trimmed,
                                                    StringComparison.OrdinalIgnoreCase
                                                )))
                                        {
                                            mealList.Add(trimmed);
                                        }
                                    }
                                }

                                if (!string.IsNullOrWhiteSpace(mealName)
                                    &&
                                    !mealList.Any(x =>
                                        string.Equals(
                                            x,
                                            mealName,
                                            StringComparison.OrdinalIgnoreCase
                                        )))
                                {
                                    mealList.Add(mealName);
                                }

                                existingRow["MealNames"] =
                                    string.Join(", ", mealList);
                            }
                            else
                            {
                                DataRow newRow = dt.NewRow();

                                newRow["IngredientName"] =
                                    ingredientName;

                                newRow["Quantity"] =
                                    scaledQuantity;

                                newRow["Unit"] = unit;

                                newRow["Category"] =
                                    string.IsNullOrWhiteSpace(category)
                                    ? "Other"
                                    : category;

                                newRow["MealNames"] = mealName;

                                dt.Rows.Add(newRow);
                            }
                        }
                    }
                }
            }

            return dt;
        }

        protected void btnManageIngredients_Click(
            object sender,
            EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            int userID =
                Convert.ToInt32(Session["UserID"]);

            int planID;

            DataTable dt =
                GetSuggestionsDataTable(userID, out planID);

            if (dt.Rows.Count == 0)
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "noSuggestions",
                    "alert('No grocery suggestions available. Generate a meal plan first.');",
                    true
                );

                return;
            }

            TransferSuggestionsToGroceryItems(
                userID,
                dt,
                planID
            );

            Response.Redirect("grocery-list.aspx");
        }

        private void TransferSuggestionsToGroceryItems(
            int userID,
            DataTable dt,
            int planID)
        {
            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction())
                {
                    try
                    {
                        // Option B: Remove old meal-plan-generated items while keeping manually added items (PlanID IS NULL).
                        string clearOldPlanItemsQuery = @"
                            DELETE FROM GroceryItems
                            WHERE UserID = @UserID
                              AND PlanID IS NOT NULL";

                        using (SqlCommand clearCmd =
                            new SqlCommand(
                                clearOldPlanItemsQuery,
                                con,
                                transaction))
                        {
                            clearCmd.Parameters.Add(
                                "@UserID",
                                SqlDbType.Int
                            ).Value = userID;

                            clearCmd.ExecuteNonQuery();
                        }

                        foreach (DataRow row in dt.Rows)
                        {
                            string itemName =
                                Convert.ToString(
                                    row["IngredientName"]).Trim();

                            decimal quantity =
                                Convert.ToDecimal(row["Quantity"]);

                            string unit =
                                Convert.ToString(row["Unit"]).Trim();

                            string category =
                                Convert.ToString(row["Category"]).Trim();

                            string mealNames =
                                Convert.ToString(
                                    row["MealNames"]).Trim();

                            if (string.IsNullOrWhiteSpace(itemName)
                                || quantity <= 0)
                            {
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(category))
                            {
                                category = "Other";
                            }

                            // Check if a manually added item with the same name & unit already exists.
                            string findQuery = @"
                                SELECT TOP 1
                                    GroceryItemID,
                                    Quantity,
                                    MealNames
                                FROM GroceryItems
                                WHERE UserID = @UserID
                                  AND LOWER(LTRIM(RTRIM(ItemName)))
                                      = LOWER(@ItemName)
                                  AND LOWER(LTRIM(RTRIM(ISNULL(Unit,''))))
                                      = LOWER(@Unit)
                                ORDER BY GroceryItemID DESC";

                            int existingID = 0;

                            decimal existingQuantity = 0m;

                            string existingMeals = "";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    findQuery,
                                    con,
                                    transaction))
                            {
                                cmd.Parameters.Add(
                                    "@UserID",
                                    SqlDbType.Int
                                ).Value = userID;

                                cmd.Parameters.Add(
                                    "@ItemName",
                                    SqlDbType.VarChar,
                                    100
                                ).Value = itemName;

                                cmd.Parameters.Add(
                                    "@Unit",
                                    SqlDbType.VarChar,
                                    30
                                ).Value = unit;

                                using (SqlDataReader dr =
                                    cmd.ExecuteReader())
                                {
                                    if (dr.Read())
                                    {
                                        existingID =
                                            Convert.ToInt32(
                                                dr["GroceryItemID"]);

                                        existingQuantity =
                                            dr["Quantity"] == DBNull.Value
                                            ? 0m
                                            : Convert.ToDecimal(
                                                dr["Quantity"]);

                                        existingMeals =
                                            dr["MealNames"] == DBNull.Value
                                            ? ""
                                            : Convert.ToString(
                                                dr["MealNames"]);
                                    }
                                }
                            }

                            // Merge with existing manual item if present.
                            if (existingID > 0)
                            {
                                string mergedMeals =
                                    MergeMealNames(
                                        existingMeals,
                                        mealNames
                                    );

                                string updateQuery = @"
                                    UPDATE GroceryItems
                                    SET PlanID = @PlanID,
                                        Quantity = @Quantity,
                                        MealNames = @MealNames
                                    WHERE GroceryItemID = @ID
                                      AND UserID = @UserID";

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                        updateQuery,
                                        con,
                                        transaction))
                                {
                                    cmd.Parameters.Add(
                                        "@PlanID",
                                        SqlDbType.Int
                                    ).Value =
                                        planID > 0
                                        ? (object)planID
                                        : DBNull.Value;

                                    SqlParameter quantityParam =
                                        cmd.Parameters.Add(
                                            "@Quantity",
                                            SqlDbType.Decimal
                                        );

                                    quantityParam.Precision = 10;
                                    quantityParam.Scale = 2;

                                    quantityParam.Value =
                                        existingQuantity + quantity;

                                    cmd.Parameters.Add(
                                        "@MealNames",
                                        SqlDbType.NVarChar,
                                        -1
                                    ).Value = mergedMeals;

                                    cmd.Parameters.Add(
                                        "@ID",
                                        SqlDbType.Int
                                    ).Value = existingID;

                                    cmd.Parameters.Add(
                                        "@UserID",
                                        SqlDbType.Int
                                    ).Value = userID;

                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Insert new grocery item for the current plan.
                                string insertQuery = @"
                                    INSERT INTO GroceryItems
                                    (
                                        UserID,
                                        PlanID,
                                        ItemName,
                                        Quantity,
                                        Unit,
                                        Category,
                                        MealNames
                                    )
                                    VALUES
                                    (
                                        @UserID,
                                        @PlanID,
                                        @ItemName,
                                        @Quantity,
                                        @Unit,
                                        @Category,
                                        @MealNames
                                    )";

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                        insertQuery,
                                        con,
                                        transaction))
                                {
                                    cmd.Parameters.Add(
                                        "@UserID",
                                        SqlDbType.Int
                                    ).Value = userID;

                                    cmd.Parameters.Add(
                                        "@PlanID",
                                        SqlDbType.Int
                                    ).Value =
                                        planID > 0
                                        ? (object)planID
                                        : DBNull.Value;

                                    cmd.Parameters.Add(
                                        "@ItemName",
                                        SqlDbType.VarChar,
                                        100
                                    ).Value = itemName;

                                    SqlParameter quantityParam =
                                        cmd.Parameters.Add(
                                            "@Quantity",
                                            SqlDbType.Decimal
                                        );

                                    quantityParam.Precision = 10;
                                    quantityParam.Scale = 2;
                                    quantityParam.Value = quantity;

                                    cmd.Parameters.Add(
                                        "@Unit",
                                        SqlDbType.VarChar,
                                        30
                                    ).Value = unit;

                                    cmd.Parameters.Add(
                                        "@Category",
                                        SqlDbType.VarChar,
                                        50
                                    ).Value = category;

                                    cmd.Parameters.Add(
                                        "@MealNames",
                                        SqlDbType.NVarChar,
                                        -1
                                    ).Value = mealNames;

                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private string MergeMealNames(
            string oldNames,
            string newNames)
        {
            List<string> meals = new List<string>();

            AddUniqueMealNames(meals, oldNames);
            AddUniqueMealNames(meals, newNames);

            return string.Join(", ", meals);
        }

        private void AddUniqueMealNames(
            List<string> meals,
            string names)
        {
            if (string.IsNullOrWhiteSpace(names))
                return;

            foreach (string name in names.Split(
                new string[] { ", " },
                StringSplitOptions.RemoveEmptyEntries))
            {
                string trimmed = name.Trim();

                if (!string.IsNullOrWhiteSpace(trimmed)
                    &&
                    !meals.Any(x =>
                        string.Equals(
                            x,
                            trimmed,
                            StringComparison.OrdinalIgnoreCase
                        )))
                {
                    meals.Add(trimmed);
                }
            }
        }
    }
}