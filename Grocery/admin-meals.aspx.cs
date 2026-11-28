using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;

namespace Grocery
{
    public partial class admin_meals : System.Web.UI.Page
    {
        public class Meal
        {
            public int id { get; set; }
            public string name { get; set; }
            public string type { get; set; }
            public string category { get; set; }
            public int baseServings { get; set; }
            public List<Ingredient> ingredients { get; set; }
        }

        public class Ingredient
        {
            public string name { get; set; }
            public decimal baseQty { get; set; }
            public string unit { get; set; }
            public string category { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            bool isAdminLoggedIn =
                Session["AdminID"] != null ||
                Session["IsAdmin"] != null ||
                Session["AdminEmail"] != null ||
                (Session["Role"] != null && Session["Role"].ToString().Equals("Admin", StringComparison.OrdinalIgnoreCase));

            if (!isAdminLoggedIn)
            {
                Response.Redirect("login.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                LoadMeals();
            }
        }

        // Load all meals from database
        private void LoadMeals()
        {
            List<Meal> meals = new List<Meal>();

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT MealID, MealName, MealType, Category, BaseServing
                                     FROM Meals
                                     ORDER BY MealName";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Meal meal = new Meal();

                            meal.id = Convert.ToInt32(reader["MealID"]);
                            meal.name = reader["MealName"].ToString();
                            meal.type = reader["MealType"].ToString();
                            meal.category = reader["Category"].ToString();
                            meal.baseServings = Convert.ToInt32(reader["BaseServing"]);
                            meal.ingredients = new List<Ingredient>();

                            meals.Add(meal);
                        }
                    }

                    // Load ingredients for each meal
                    foreach (Meal meal in meals)
                    {
                        string ingredientQuery = @"SELECT IngredientName, Quantity, Unit, IngredientCategory
                                                   FROM MealIngredients
                                                   WHERE MealID = @MealID
                                                   ORDER BY MealIngredientID";

                        using (SqlCommand cmd = new SqlCommand(ingredientQuery, con))
                        {
                            cmd.Parameters.Add("@MealID", SqlDbType.Int).Value = meal.id;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    Ingredient ingredient = new Ingredient();

                                    ingredient.name = reader["IngredientName"].ToString();
                                    ingredient.baseQty = Convert.ToDecimal(reader["Quantity"]);
                                    ingredient.unit = reader["Unit"].ToString();
                                    ingredient.category = reader["IngredientCategory"].ToString();

                                    meal.ingredients.Add(ingredient);
                                }
                            }
                        }
                    }
                }

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                hfMealsJson.Value = serializer.Serialize(meals);
            }
            catch (Exception ex)
            {
                hfMealsJson.Value = "[]";
                ShowMessage("Unable to load meals from database.\\n\\n" + ex.Message);
            }
        }

        // Add or update meal (reflects in Meals, MealIngredients, and User Meal Planner)
        protected void btnSaveMealDB_Click(object sender, EventArgs e)
        {
            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                Meal meal = serializer.Deserialize<Meal>(hfMealPayload.Value);

                if (meal == null)
                {
                    LoadMeals();
                    ShowMessage("Invalid meal data.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(meal.name))
                {
                    LoadMeals();
                    ShowMessage("Please enter meal name.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(meal.type))
                {
                    LoadMeals();
                    ShowMessage("Please select meal type.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(meal.category))
                {
                    LoadMeals();
                    ShowMessage("Please select meal category.");
                    return;
                }

                if (meal.baseServings <= 0)
                {
                    LoadMeals();
                    ShowMessage("Base servings must be greater than zero.");
                    return;
                }

                if (meal.ingredients == null)
                {
                    meal.ingredients = new List<Ingredient>();
                }

                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        int mealID = meal.id;

                        try
                        {
                            if (meal.id > 0)
                            {
                                // Update existing meal in Meals table
                                string updateQuery = @"UPDATE Meals
                                                       SET MealName = @MealName,
                                                           MealType = @MealType,
                                                           Category = @Category,
                                                           BaseServing = @BaseServing
                                                       WHERE MealID = @MealID";

                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    cmd.Parameters.Add("@MealName", SqlDbType.VarChar, 100).Value = meal.name.Trim();
                                    cmd.Parameters.Add("@MealType", SqlDbType.VarChar, 30).Value = meal.type.Trim();
                                    cmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = meal.category.Trim();
                                    cmd.Parameters.Add("@BaseServing", SqlDbType.Int).Value = meal.baseServings;
                                    cmd.Parameters.Add("@MealID", SqlDbType.Int).Value = meal.id;

                                    cmd.ExecuteNonQuery();
                                }

                                // Replace old ingredients in MealIngredients table
                                string deleteIngredients = @"DELETE FROM MealIngredients
                                                             WHERE MealID = @MealID";

                                using (SqlCommand cmd = new SqlCommand(deleteIngredients, con, transaction))
                                {
                                    cmd.Parameters.Add("@MealID", SqlDbType.Int).Value = meal.id;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Insert new meal into Meals table
                                string insertQuery = @"INSERT INTO Meals
                                                       (MealName, MealType, Category, BaseServing)
                                                       OUTPUT INSERTED.MealID
                                                       VALUES
                                                       (@MealName, @MealType, @Category, @BaseServing)";

                                using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                                {
                                    cmd.Parameters.Add("@MealName", SqlDbType.VarChar, 100).Value = meal.name.Trim();
                                    cmd.Parameters.Add("@MealType", SqlDbType.VarChar, 30).Value = meal.type.Trim();
                                    cmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = meal.category.Trim();
                                    cmd.Parameters.Add("@BaseServing", SqlDbType.Int).Value = meal.baseServings;

                                    mealID = Convert.ToInt32(cmd.ExecuteScalar());
                                }
                            }

                            // Insert ingredients into MealIngredients table
                            foreach (Ingredient ingredient in meal.ingredients)
                            {
                                if (ingredient == null || string.IsNullOrWhiteSpace(ingredient.name))
                                {
                                    continue;
                                }

                                string ingredientQuery = @"INSERT INTO MealIngredients
                                                           (MealID, IngredientName, Quantity, Unit, IngredientCategory)
                                                           VALUES
                                                           (@MealID, @IngredientName, @Quantity, @Unit, @IngredientCategory)";

                                using (SqlCommand cmd = new SqlCommand(ingredientQuery, con, transaction))
                                {
                                    cmd.Parameters.Add("@MealID", SqlDbType.Int).Value = mealID;
                                    cmd.Parameters.Add("@IngredientName", SqlDbType.VarChar, 100).Value = ingredient.name.Trim();

                                    SqlParameter qtyParam = cmd.Parameters.Add("@Quantity", SqlDbType.Decimal);
                                    qtyParam.Precision = 10;
                                    qtyParam.Scale = 2;
                                    qtyParam.Value = ingredient.baseQty;

                                    cmd.Parameters.Add("@Unit", SqlDbType.VarChar, 20).Value = (ingredient.unit ?? "").Trim();
                                    cmd.Parameters.Add("@IngredientCategory", SqlDbType.VarChar, 50).Value =
                                        string.IsNullOrWhiteSpace(ingredient.category) ? "Other" : ingredient.category.Trim();

                                    cmd.ExecuteNonQuery();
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

                Response.Redirect("admin-meals.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                LoadMeals();
                ShowMessage("Unable to save meal.\\n\\n" + ex.Message);
            }
        }

        // Delete meal from PlanMeals, MealIngredients, and Meals
        protected void btnDeleteMealDB_Click(object sender, EventArgs e)
        {
            try
            {
                int mealID = Convert.ToInt32(hfDeleteMealID.Value);

                if (mealID <= 0)
                {
                    LoadMeals();
                    ShowMessage("Invalid Meal ID.");
                    return;
                }

                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // 1. Remove references from user PlanMeals
                            string deletePlanMeals = @"DELETE FROM PlanMeals
                                                       WHERE MealID = @MealID";

                            using (SqlCommand cmd = new SqlCommand(deletePlanMeals, con, transaction))
                            {
                                cmd.Parameters.Add("@MealID", SqlDbType.Int).Value = mealID;
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Remove ingredients from MealIngredients
                            string deleteIngredients = @"DELETE FROM MealIngredients
                                                         WHERE MealID = @MealID";

                            using (SqlCommand cmd = new SqlCommand(deleteIngredients, con, transaction))
                            {
                                cmd.Parameters.Add("@MealID", SqlDbType.Int).Value = mealID;
                                cmd.ExecuteNonQuery();
                            }

                            // 3. Delete meal from Meals
                            string deleteMeal = @"DELETE FROM Meals
                                                  WHERE MealID = @MealID";

                            using (SqlCommand cmd = new SqlCommand(deleteMeal, con, transaction))
                            {
                                cmd.Parameters.Add("@MealID", SqlDbType.Int).Value = mealID;
                                cmd.ExecuteNonQuery();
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

                Response.Redirect("admin-meals.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                LoadMeals();
                ShowMessage("Unable to delete meal.\\n\\n" + ex.Message);
            }
        }

        private void ShowMessage(string message)
        {
            string safeMessage = message.Replace("\\", "\\\\")
                                        .Replace("'", "\\'")
                                        .Replace("\r", "")
                                        .Replace("\n", "\\n");

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "mealMessage",
                "alert('" + safeMessage + "');",
                true
            );
        }
    }
}