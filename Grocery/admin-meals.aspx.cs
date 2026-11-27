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
            if (Session["IsAdmin"] == null && Session["AdminEmail"] == null)
            {
                Response.Redirect("admin-login.aspx");
                return;
            }

            LoadMeals();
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
                                                  WHERE MealID = @MealID";

                        using (SqlCommand cmd = new SqlCommand(ingredientQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@MealID", meal.id);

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

                string message = "Unable to load meals from database.\\n\\n" + ex.Message;

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "loadMealsError",
                    "alert('" + message.Replace("'", "\\'") + "');",
                    true
                );
            }
        }

        // Add or update meal
        protected void btnSaveMealDB_Click(object sender, EventArgs e)
        {
            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();

                Meal meal = serializer.Deserialize<Meal>(hfMealPayload.Value);

                if (meal == null)
                {
                    ShowMessage("Invalid meal data.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(meal.name))
                {
                    ShowMessage("Please enter meal name.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(meal.type))
                {
                    ShowMessage("Please select meal type.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(meal.category))
                {
                    ShowMessage("Please select meal category.");
                    return;
                }

                if (meal.baseServings <= 0)
                {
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
                            // Update existing meal
                            if (meal.id > 0)
                            {
                                string updateQuery = @"UPDATE Meals
                                                       SET MealName = @MealName,
                                                           MealType = @MealType,
                                                           Category = @Category,
                                                           BaseServing = @BaseServing
                                                       WHERE MealID = @MealID";

                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@MealName", meal.name);
                                    cmd.Parameters.AddWithValue("@MealType", meal.type);
                                    cmd.Parameters.AddWithValue("@Category", meal.category);
                                    cmd.Parameters.AddWithValue("@BaseServing", meal.baseServings);
                                    cmd.Parameters.AddWithValue("@MealID", meal.id);

                                    cmd.ExecuteNonQuery();
                                }

                                // Remove old ingredients before inserting updated ones
                                string deleteIngredients = @"DELETE FROM MealIngredients
                                                            WHERE MealID = @MealID";

                                using (SqlCommand cmd = new SqlCommand(deleteIngredients, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@MealID", meal.id);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Insert new meal
                                string insertQuery = @"INSERT INTO Meals
                                                       (MealName, MealType, Category, BaseServing)
                                                       OUTPUT INSERTED.MealID
                                                       VALUES
                                                       (@MealName, @MealType, @Category, @BaseServing)";

                                using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@MealName", meal.name);
                                    cmd.Parameters.AddWithValue("@MealType", meal.type);
                                    cmd.Parameters.AddWithValue("@Category", meal.category);
                                    cmd.Parameters.AddWithValue("@BaseServing", meal.baseServings);

                                    mealID = Convert.ToInt32(cmd.ExecuteScalar());
                                }
                            }

                            // Insert ingredients
                            foreach (Ingredient ingredient in meal.ingredients)
                            {
                                if (ingredient == null ||
                                    string.IsNullOrWhiteSpace(ingredient.name))
                                {
                                    continue;
                                }

                                string ingredientQuery = @"INSERT INTO MealIngredients
                                                            (MealID, IngredientName, Quantity, Unit, IngredientCategory)
                                                          VALUES
                                                            (@MealID, @IngredientName, @Quantity, @Unit, @IngredientCategory)";

                                using (SqlCommand cmd = new SqlCommand(ingredientQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@MealID", mealID);
                                    cmd.Parameters.AddWithValue("@IngredientName", ingredient.name);
                                    cmd.Parameters.AddWithValue("@Quantity", ingredient.baseQty);
                                    cmd.Parameters.AddWithValue("@Unit", ingredient.unit ?? "");
                                    cmd.Parameters.AddWithValue("@IngredientCategory", ingredient.category ?? "");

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
                ShowMessage("Unable to save meal.\\n\\n" + ex.Message);
            }
        }

        // Delete meal
        protected void btnDeleteMealDB_Click(object sender, EventArgs e)
        {
            try
            {
                int mealID = Convert.ToInt32(hfDeleteMealID.Value);

                if (mealID <= 0)
                {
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
                            // Delete plan meals referencing this meal first to avoid FK constraint error
                            string deletePlanMeals = @"DELETE FROM PlanMeals
                                                       WHERE MealID = @MealID";

                            using (SqlCommand cmd = new SqlCommand(deletePlanMeals, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@MealID", mealID);
                                cmd.ExecuteNonQuery();
                            }

                            // Delete ingredients first
                            string deleteIngredients = @"DELETE FROM MealIngredients
                                                        WHERE MealID = @MealID";

                            using (SqlCommand cmd = new SqlCommand(deleteIngredients, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@MealID", mealID);
                                cmd.ExecuteNonQuery();
                            }

                            // Delete meal
                            string deleteMeal = @"DELETE FROM Meals
                                                  WHERE MealID = @MealID";

                            using (SqlCommand cmd = new SqlCommand(deleteMeal, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@MealID", mealID);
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
                ShowMessage("Unable to delete meal.\\n\\n" + ex.Message);
            }
        }

        // Display message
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