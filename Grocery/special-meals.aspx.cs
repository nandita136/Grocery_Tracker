using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace Grocery
{
    public partial class special_meals : System.Web.UI.Page
    {
        private int CurrentUserID
        {
            get
            {
                if (Session["UserID"] == null)
                    return 0;

                return Convert.ToInt32(Session["UserID"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentUserID == 0)
            {
                Response.Redirect("login.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                BindMeals();
                BindUserRequests();
            }
        }

        // =========================================
        // 1. LOAD MEALS FROM SQL SERVER (SAME AS MEAL PLANNER)
        // =========================================
        private void BindMeals()
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT MealID, MealName
                    FROM Meals
                    ORDER BY MealName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    rptMeals.DataSource = dt;
                    rptMeals.DataBind();
                }
            }
        }

        // =========================================
        // 2. GENERATE SCALED INGREDIENTS FOR SPECIAL MEALS
        // =========================================
        protected void generate_special_Click(object sender, EventArgs e)
        {
            string[] selectedRaw = Request.Form.GetValues("selectedMealIds");
            List<int> selectedMealIds = new List<int>();

            if (selectedRaw != null)
            {
                foreach (string s in selectedRaw)
                {
                    int id;
                    if (int.TryParse(s, out id) && id > 0 && !selectedMealIds.Contains(id))
                    {
                        selectedMealIds.Add(id);
                    }
                }
            }

            // Re-bind meals & requests so page state stays intact
            BindMeals();
            BindUserRequests();

            if (selectedMealIds.Count == 0)
            {
                pnlSpecialResult.Visible = false;
                ShowAlert("Please select at least one meal.");
                return;
            }

            int people = 2;
            if (!int.TryParse(hfSpecialPeople.Value, out people) || people <= 0)
            {
                if (!int.TryParse(custom_people.Text, out people) || people <= 0)
                {
                    ShowAlert("Please enter a valid number of people.");
                    return;
                }
            }

            DataTable resultDt = BuildScaledIngredients(selectedMealIds, people, out List<string> selectedMealNames);

            if (resultDt.Rows.Count == 0)
            {
                pnlSpecialResult.Visible = false;
                ShowAlert("No ingredients found for the selected meals.");
                return;
            }

            // Store generated table in Session so "Add to Grocery List" can save it to GroceryItems
            Session["SpecialMealGeneratedItems"] = resultDt;

            litResultOccasion.Text = HttpUtility.HtmlEncode(occasion.SelectedValue);
            litResultSummary.Text = HttpUtility.HtmlEncode(
                people + " people · " + string.Join(", ", selectedMealNames)
            );

            rptGeneratedIngredients.DataSource = resultDt;
            rptGeneratedIngredients.DataBind();
            pnlSpecialResult.Visible = true;
        }

        private DataTable BuildScaledIngredients(
            List<int> mealIds,
            int people,
            out List<string> mealNames)
        {
            mealNames = new List<string>();

            DataTable dt = new DataTable();
            dt.Columns.Add("IngredientName", typeof(string));
            dt.Columns.Add("Quantity", typeof(decimal));
            dt.Columns.Add("Unit", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("MealNames", typeof(string));

            List<string> paramNames = new List<string>();
            for (int i = 0; i < mealIds.Count; i++)
            {
                paramNames.Add("@MealID" + i);
            }

            string query = @"
                SELECT
                    M.MealName,
                    M.BaseServing,
                    MI.IngredientName,
                    MI.Quantity,
                    MI.Unit,
                    MI.IngredientCategory
                FROM Meals M
                INNER JOIN MealIngredients MI
                    ON M.MealID = MI.MealID
                WHERE M.MealID IN (" + string.Join(",", paramNames) + @")
                ORDER BY MI.IngredientName";

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    for (int i = 0; i < mealIds.Count; i++)
                    {
                        cmd.Parameters.Add(paramNames[i], SqlDbType.Int).Value = mealIds[i];
                    }

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string mealName = Convert.ToString(reader["MealName"]).Trim();
                            if (!string.IsNullOrWhiteSpace(mealName) &&
                                !mealNames.Any(x => string.Equals(x, mealName, StringComparison.OrdinalIgnoreCase)))
                            {
                                mealNames.Add(mealName);
                            }

                            string ingredientName = Convert.ToString(reader["IngredientName"]).Trim();
                            string unit = Convert.ToString(reader["Unit"]).Trim();
                            string category = Convert.ToString(reader["IngredientCategory"]).Trim();

                            int baseServing = reader["BaseServing"] == DBNull.Value
                                ? 1
                                : Convert.ToInt32(reader["BaseServing"]);
                            if (baseServing <= 0) baseServing = 1;

                            decimal baseQty = reader["Quantity"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(reader["Quantity"]);

                            decimal scaledQty = Math.Round((baseQty * people) / baseServing, 2);

                            DataRow existingRow = null;
                            foreach (DataRow row in dt.Rows)
                            {
                                if (string.Equals(Convert.ToString(row["IngredientName"]), ingredientName, StringComparison.OrdinalIgnoreCase) &&
                                    string.Equals(Convert.ToString(row["Unit"]), unit, StringComparison.OrdinalIgnoreCase))
                                {
                                    existingRow = row;
                                    break;
                                }
                            }

                            if (existingRow != null)
                            {
                                existingRow["Quantity"] = Convert.ToDecimal(existingRow["Quantity"]) + scaledQty;

                                string oldMeals = Convert.ToString(existingRow["MealNames"]);
                                List<string> merged = oldMeals
                                    .Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries)
                                    .ToList();

                                if (!string.IsNullOrWhiteSpace(mealName) &&
                                    !merged.Any(x => string.Equals(x, mealName, StringComparison.OrdinalIgnoreCase)))
                                {
                                    merged.Add(mealName);
                                }

                                existingRow["MealNames"] = string.Join(", ", merged);
                            }
                            else
                            {
                                DataRow newRow = dt.NewRow();
                                newRow["IngredientName"] = ingredientName;
                                newRow["Quantity"] = scaledQty;
                                newRow["Unit"] = unit;
                                newRow["Category"] = string.IsNullOrWhiteSpace(category) ? "Other" : category;
                                newRow["MealNames"] = mealName;
                                dt.Rows.Add(newRow);
                            }
                        }
                    }
                }
            }

            return dt;
        }

        // =========================================
        // 3. ADD GENERATED INGREDIENTS TO GROCERY LIST
        // =========================================
        protected void btnAddGeneratedToGrocery_Click(object sender, EventArgs e)
        {
            DataTable dt = Session["SpecialMealGeneratedItems"] as DataTable;

            if (dt == null || dt.Rows.Count == 0)
            {
                BindMeals();
                BindUserRequests();
                ShowAlert("Please generate a special meal list first.");
                return;
            }

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            string itemName = Convert.ToString(row["IngredientName"]).Trim();
                            decimal quantity = Convert.ToDecimal(row["Quantity"]);
                            string unit = Convert.ToString(row["Unit"]).Trim();
                            string category = Convert.ToString(row["Category"]).Trim();
                            string mealNames = Convert.ToString(row["MealNames"]).Trim();

                            if (string.IsNullOrWhiteSpace(itemName) || quantity <= 0)
                                continue;

                            if (string.IsNullOrWhiteSpace(category))
                                category = "Other";

                            string findQuery = @"
                                SELECT TOP 1 GroceryItemID, Quantity, MealNames
                                FROM GroceryItems
                                WHERE UserID = @UserID
                                  AND LOWER(LTRIM(RTRIM(ItemName))) = LOWER(@ItemName)
                                  AND LOWER(LTRIM(RTRIM(ISNULL(Unit,'')))) = LOWER(@Unit)
                                ORDER BY GroceryItemID DESC";

                            int existingID = 0;
                            decimal existingQty = 0m;
                            string existingMeals = "";

                            using (SqlCommand cmd = new SqlCommand(findQuery, con, transaction))
                            {
                                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;
                                cmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 150).Value = itemName;
                                cmd.Parameters.Add("@Unit", SqlDbType.VarChar, 30).Value = unit;

                                using (SqlDataReader dr = cmd.ExecuteReader())
                                {
                                    if (dr.Read())
                                    {
                                        existingID = Convert.ToInt32(dr["GroceryItemID"]);
                                        existingQty = dr["Quantity"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["Quantity"]);
                                        existingMeals = dr["MealNames"] == DBNull.Value ? "" : Convert.ToString(dr["MealNames"]);
                                    }
                                }
                            }

                            if (existingID > 0)
                            {
                                List<string> meals = existingMeals
                                    .Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries)
                                    .ToList();

                                foreach (string m in mealNames.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (!meals.Any(x => string.Equals(x, m.Trim(), StringComparison.OrdinalIgnoreCase)))
                                    {
                                        meals.Add(m.Trim());
                                    }
                                }

                                string updateQuery = @"
                                    UPDATE GroceryItems
                                    SET Quantity = @Quantity,
                                        MealNames = @MealNames
                                    WHERE GroceryItemID = @ID
                                      AND UserID = @UserID";

                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    SqlParameter qtyParam = cmd.Parameters.Add("@Quantity", SqlDbType.Decimal);
                                    qtyParam.Precision = 10;
                                    qtyParam.Scale = 2;
                                    qtyParam.Value = existingQty + quantity;

                                    cmd.Parameters.Add("@MealNames", SqlDbType.NVarChar).Value = string.Join(", ", meals);
                                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = existingID;
                                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;

                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string insertQuery = @"
                                    INSERT INTO GroceryItems
                                    (
                                        UserID,
                                        ItemName,
                                        Quantity,
                                        Unit,
                                        Category,
                                        MealNames
                                    )
                                    VALUES
                                    (
                                        @UserID,
                                        @ItemName,
                                        @Quantity,
                                        @Unit,
                                        @Category,
                                        @MealNames
                                    )";

                                using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                                {
                                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;
                                    cmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 150).Value = itemName;

                                    SqlParameter qtyParam = cmd.Parameters.Add("@Quantity", SqlDbType.Decimal);
                                    qtyParam.Precision = 10;
                                    qtyParam.Scale = 2;
                                    qtyParam.Value = quantity;

                                    cmd.Parameters.Add("@Unit", SqlDbType.VarChar, 30).Value = unit;
                                    cmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = category;
                                    cmd.Parameters.Add("@MealNames", SqlDbType.NVarChar).Value = mealNames;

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

            Session.Remove("SpecialMealGeneratedItems");
            Session["GrocerySessionInitialized"] = true;
            Response.Redirect("grocery-list.aspx");
        }

        // =========================================
        // 4. INSERT MEAL REQUEST INTO SpecialMealRequests TABLE
        // =========================================
        protected void btnRequestMeal_Click(object sender, EventArgs e)
        {
            string requestedMeal = meal_request.Text.Trim();
            string selectedOccasion = request_occasion.SelectedValue;
            string requirements = txtRequirements.Text.Trim();

            int members = 0;
            if (request_people.SelectedValue == "custom")
            {
                int.TryParse(request_custom_people.Text.Trim(), out members);
            }
            else
            {
                int.TryParse(request_people.SelectedValue, out members);
            }

            if (string.IsNullOrWhiteSpace(requestedMeal))
            {
                BindMeals();
                BindUserRequests();
                ShowAlert("Please enter a meal or dish name.");
                return;
            }

            if (members <= 0)
            {
                BindMeals();
                BindUserRequests();
                ShowAlert("Please enter a valid number of people.");
                return;
            }

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string insertQuery = @"
                    INSERT INTO SpecialMealRequests
                    (
                        UserID,
                        RequestedMealName,
                        Occasion,
                        NumberOfMembers,
                        Requirements,
                        RequestDate,
                        Status
                    )
                    VALUES
                    (
                        @UserID,
                        @RequestedMealName,
                        @Occasion,
                        @NumberOfMembers,
                        @Requirements,
                        GETDATE(),
                        'Pending'
                    )";

                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;
                    cmd.Parameters.Add("@RequestedMealName", SqlDbType.VarChar, 100).Value = requestedMeal;
                    cmd.Parameters.Add("@Occasion", SqlDbType.VarChar, 100).Value = selectedOccasion;
                    cmd.Parameters.Add("@NumberOfMembers", SqlDbType.Int).Value = members;

                    if (string.IsNullOrWhiteSpace(requirements))
                        cmd.Parameters.Add("@Requirements", SqlDbType.VarChar, 500).Value = DBNull.Value;
                    else
                        cmd.Parameters.Add("@Requirements", SqlDbType.VarChar, 500).Value = requirements;

                    cmd.ExecuteNonQuery();
                }
            }

            meal_request.Text = "";
            txtRequirements.Text = "";
            request_custom_people.Text = "";

            BindMeals();
            BindUserRequests();
            ShowAlert("Meal request submitted successfully!");
        }

        // =========================================
        // 5. LOAD LIVE REQUEST STATUS FROM SpecialMealRequests
        // =========================================
        private void BindUserRequests()
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT
                        RequestID,
                        RequestedMealName,
                        Occasion,
                        NumberOfMembers,
                        Requirements,
                        RequestDate,
                        Status
                    FROM SpecialMealRequests
                    WHERE UserID = @UserID
                    ORDER BY RequestDate DESC, RequestID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        rptRequests.DataSource = dt;
                        rptRequests.DataBind();
                        phNoRequests.Visible = dt.Rows.Count == 0;
                    }
                }
            }
        }

        private void ShowAlert(string message)
        {
            string safe = message
                .Replace("\\", "\\\\")
                .Replace("'", "\\'")
                .Replace("\r", "")
                .Replace("\n", "");

            ClientScript.RegisterStartupScript(
                this.GetType(),
                Guid.NewGuid().ToString(),
                "alert('" + safe + "');",
                true
            );
        }
    }
}