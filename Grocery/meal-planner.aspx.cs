using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;

namespace Grocery
{
    public partial class meal_planner : System.Web.UI.Page
    {
        public class Ingredient
        {
            public string Name { get; set; }
            public double Quantity { get; set; }
            public string Unit { get; set; }
        }

        public class MealDetails
        {
            public int MealID { get; set; }
            public string MealName { get; set; }
            public int BaseServing { get; set; }
            public List<Ingredient> Ingredients { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            // Clear the previous generated suggestions whenever
            // Meal Planner is opened or submitted.
            Session["SuggestionsPlanID"] = null;
            Session["MealIngredients"] = null;

            if (!IsPostBack)
            {
                LoadMeals();
            }
        }

        private void LoadMeals()
        {
            LoadMealDropdown(ddlMondayBreakfast, "Breakfast");
            LoadMealDropdown(ddlMondayLunch, "Lunch");
            LoadMealDropdown(ddlMondayDinner, "Dinner");

            LoadMealDropdown(ddlTuesdayBreakfast, "Breakfast");
            LoadMealDropdown(ddlTuesdayLunch, "Lunch");
            LoadMealDropdown(ddlTuesdayDinner, "Dinner");

            LoadMealDropdown(ddlWednesdayBreakfast, "Breakfast");
            LoadMealDropdown(ddlWednesdayLunch, "Lunch");
            LoadMealDropdown(ddlWednesdayDinner, "Dinner");

            LoadMealDropdown(ddlThursdayBreakfast, "Breakfast");
            LoadMealDropdown(ddlThursdayLunch, "Lunch");
            LoadMealDropdown(ddlThursdayDinner, "Dinner");

            LoadMealDropdown(ddlFridayBreakfast, "Breakfast");
            LoadMealDropdown(ddlFridayLunch, "Lunch");
            LoadMealDropdown(ddlFridayDinner, "Dinner");

            LoadMealDropdown(ddlSaturdayBreakfast, "Breakfast");
            LoadMealDropdown(ddlSaturdayLunch, "Lunch");
            LoadMealDropdown(ddlSaturdayDinner, "Dinner");

            LoadMealDropdown(ddlSundayBreakfast, "Breakfast");
            LoadMealDropdown(ddlSundayLunch, "Lunch");
            LoadMealDropdown(ddlSundayDinner, "Dinner");
        }

        private void LoadMealDropdown(
            DropDownList dropdown,
            string mealType)
        {
            dropdown.Items.Clear();
            dropdown.Items.Add(new ListItem("-- Select Meal --", ""));

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT MealID, MealName
                        FROM Meals
                        WHERE MealType = @MealType
                        ORDER BY MealName";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@MealType", mealType);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dropdown.Items.Add(
                                    new ListItem(
                                        reader["MealName"].ToString(),
                                        reader["MealID"].ToString()
                                    )
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Dropdown remains empty if database loading fails.
            }
        }

        private MealDetails GetMealDetails(int mealID)
        {
            MealDetails meal = null;

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string mealQuery = @"
                    SELECT MealID, MealName, BaseServing
                    FROM Meals
                    WHERE MealID = @MealID";

                using (SqlCommand cmd = new SqlCommand(mealQuery, con))
                {
                    cmd.Parameters.AddWithValue("@MealID", mealID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            meal = new MealDetails
                            {
                                MealID = Convert.ToInt32(reader["MealID"]),
                                MealName = reader["MealName"].ToString(),
                                BaseServing = Convert.ToInt32(reader["BaseServing"]),
                                Ingredients = new List<Ingredient>()
                            };
                        }
                    }
                }

                if (meal == null)
                {
                    return null;
                }

                string ingredientQuery = @"
                    SELECT IngredientName, Quantity, Unit
                    FROM MealIngredients
                    WHERE MealID = @MealID";

                using (SqlCommand cmd = new SqlCommand(
                    ingredientQuery, con))
                {
                    cmd.Parameters.AddWithValue("@MealID", mealID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            meal.Ingredients.Add(new Ingredient
                            {
                                Name = reader["IngredientName"].ToString(),
                                Quantity = Convert.ToDouble(reader["Quantity"]),
                                Unit = reader["Unit"].ToString()
                            });
                        }
                    }
                }
            }

            return meal;
        }

        private double CalculateQuantity(
            double baseQuantity,
            int basePeople,
            int selectedPeople)
        {
            if (basePeople <= 0)
            {
                basePeople = 2;
            }

            return (baseQuantity * selectedPeople) / basePeople;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int people = 2;

            if (int.TryParse(hfPeople.Value, out int selectedPeople)
                && selectedPeople > 0)
            {
                people = selectedPeople;
            }

            var dayMealMap =
                new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "Monday",
                    new Dictionary<string, string>
                    {
                        { "breakfast", ddlMondayBreakfast.SelectedValue },
                        { "lunch", ddlMondayLunch.SelectedValue },
                        { "dinner", ddlMondayDinner.SelectedValue }
                    }
                },
                {
                    "Tuesday",
                    new Dictionary<string, string>
                    {
                        { "breakfast", ddlTuesdayBreakfast.SelectedValue },
                        { "lunch", ddlTuesdayLunch.SelectedValue },
                        { "dinner", ddlTuesdayDinner.SelectedValue }
                    }
                },
                {
                    "Wednesday",
                    new Dictionary<string, string>
                    {
                        { "breakfast", ddlWednesdayBreakfast.SelectedValue },
                        { "lunch", ddlWednesdayLunch.SelectedValue },
                        { "dinner", ddlWednesdayDinner.SelectedValue }
                    }
                },
                {
                    "Thursday",
                    new Dictionary<string, string>
                    {
                        { "breakfast", ddlThursdayBreakfast.SelectedValue },
                        { "lunch", ddlThursdayLunch.SelectedValue },
                        { "dinner", ddlThursdayDinner.SelectedValue }
                    }
                },
                {
                    "Friday",
                    new Dictionary<string, string>
                    {
                        { "breakfast", ddlFridayBreakfast.SelectedValue },
                        { "lunch", ddlFridayLunch.SelectedValue },
                        { "dinner", ddlFridayDinner.SelectedValue }
                    }
                },
                {
                    "Saturday",
                    new Dictionary<string, string>
                    {
                        { "breakfast", ddlSaturdayBreakfast.SelectedValue },
                        { "lunch", ddlSaturdayLunch.SelectedValue },
                        { "dinner", ddlSaturdayDinner.SelectedValue }
                    }
                },
                {
                    "Sunday",
                    new Dictionary<string, string>
                    {
                        { "breakfast", ddlSundayBreakfast.SelectedValue },
                        { "lunch", ddlSundayLunch.SelectedValue },
                        { "dinner", ddlSundayDinner.SelectedValue }
                    }
                }
            };

            // Check whether at least one meal is selected.
            bool hasSelectedMeal = dayMealMap.Values
                .SelectMany(day => day.Values)
                .Any(value => !string.IsNullOrEmpty(value));

            if (!hasSelectedMeal)
            {
                // Clear previous generated suggestions.
                Session["SuggestionsPlanID"] = null;
                Session["MealIngredients"] = null;

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "noMealsSelected",
                    "alert('Please select at least one meal first.');",
                    true
                );

                return;
            }

            var aggregatedIngredients =
                new Dictionary<string, Ingredient>();

            var mealNamesPlan =
                new Dictionary<string, Dictionary<string, string>>();

            try
            {
                int userID = Convert.ToInt32(Session["UserID"]);

                // Calculate Monday of the current week.
                DateTime today = DateTime.Today;

                int daysFromMonday =
                    ((int)today.DayOfWeek + 6) % 7;

                DateTime weekStartDate =
                    today.AddDays(-daysFromMonday);

                // Save weekly plan and selected meals.
                int planID = SaveWeeklyPlan(
                    userID,
                    weekStartDate,
                    people,
                    dayMealMap
                );

                // Store the exact plan generated now.
                Session["SuggestionsPlanID"] = planID;

                foreach (var dayPair in dayMealMap)
                {
                    var dayMealNames =
                        new Dictionary<string, string>();

                    foreach (var mealTypePair in dayPair.Value)
                    {
                        string mealIDString = mealTypePair.Value;
                        string mealType = mealTypePair.Key;

                        dayMealNames[mealType] = "";

                        if (string.IsNullOrEmpty(mealIDString))
                        {
                            continue;
                        }

                        int mealID;

                        if (!int.TryParse(mealIDString, out mealID))
                        {
                            continue;
                        }

                        MealDetails meal = GetMealDetails(mealID);

                        if (meal == null)
                        {
                            continue;
                        }

                        dayMealNames[mealType] = meal.MealName;

                        foreach (Ingredient ing in meal.Ingredients)
                        {
                            double scaledQuantity = CalculateQuantity(
                                ing.Quantity,
                                meal.BaseServing,
                                people
                            );

                            string key = ing.Name.Trim().ToLower()
                                + "|" + ing.Unit.Trim().ToLower();

                            if (aggregatedIngredients.ContainsKey(key))
                            {
                                aggregatedIngredients[key].Quantity
                                    += scaledQuantity;
                            }
                            else
                            {
                                aggregatedIngredients[key] =
                                    new Ingredient
                                    {
                                        Name = ing.Name,
                                        Quantity = scaledQuantity,
                                        Unit = ing.Unit
                                    };
                            }
                        }
                    }

                    mealNamesPlan[dayPair.Key] = dayMealNames;
                }

                Session["MealIngredients"] =
                    aggregatedIngredients.Values.ToList();

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                string daysJson =
                    serializer.Serialize(mealNamesPlan);

                string peopleJson =
                    serializer.Serialize(people);

                string syncScript = @"
                    var user = getCurrentUser();

                    if (user) {
                        var plans = getData('mealPlans') || [];

                        var existing = plans.find(function(p) {
                            return p.userId === user.id;
                        });

                        var newPlan = {
                            id: existing ? existing.id : generateId(plans),
                            userId: user.id,
                            week: '" + weekStartDate.ToString("yyyy-MM-dd") + @"',
                            servings: " + peopleJson + @",
                            days: " + daysJson + @"
                        };

                        if (existing) {
                            Object.assign(existing, newPlan);
                        } else {
                            plans.push(newPlan);
                        }

                        saveData('mealPlans', plans);
                    }

                    window.location.href = 'grocery-suggestions.aspx';
                ";

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "saveMealPlanAndRedirect",
                    syncScript,
                    true
                );
            }
            catch (Exception ex)
            {
                // Clear generated suggestions if saving fails.
                Session["SuggestionsPlanID"] = null;
                Session["MealIngredients"] = null;

                string errorMessage =
                    HttpUtility.JavaScriptStringEncode(ex.Message);

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "mealPlannerError",
                    "alert('Unable to create meal plan. " +
                    errorMessage + "');",
                    true
                );
            }
        }

        private int SaveWeeklyPlan(
            int userID,
            DateTime weekStartDate,
            int people,
            Dictionary<string, Dictionary<string, string>> dayMealMap)
        {
            int planID = 0;

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string checkQuery = @"
                            SELECT PlanID
                            FROM WeeklyPlans
                            WHERE UserID = @UserID
                              AND WeekStartDate = @WeekStartDate";

                        using (SqlCommand cmd = new SqlCommand(
                            checkQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userID);

                            cmd.Parameters.AddWithValue(
                                "@WeekStartDate", weekStartDate);

                            object result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                            {
                                planID = Convert.ToInt32(result);
                            }
                        }

                        if (planID > 0)
                        {
                            string updateQuery = @"
                                UPDATE WeeklyPlans
                                SET NumberOfMembers = @NumberOfMembers
                                WHERE PlanID = @PlanID";

                            using (SqlCommand cmd = new SqlCommand(
                                updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@NumberOfMembers", people);

                                cmd.Parameters.AddWithValue(
                                    "@PlanID", planID);

                                cmd.ExecuteNonQuery();
                            }

                            string deleteQuery = @"
                                DELETE FROM PlanMeals
                                WHERE PlanID = @PlanID";

                            using (SqlCommand cmd = new SqlCommand(
                                deleteQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@PlanID", planID);

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string insertPlanQuery = @"
                                INSERT INTO WeeklyPlans
                                    (UserID, WeekStartDate, NumberOfMembers)
                                VALUES
                                    (@UserID, @WeekStartDate, @NumberOfMembers);

                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand cmd = new SqlCommand(
                                insertPlanQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@UserID", userID);

                                cmd.Parameters.AddWithValue(
                                    "@WeekStartDate", weekStartDate);

                                cmd.Parameters.AddWithValue(
                                    "@NumberOfMembers", people);

                                planID = Convert.ToInt32(
                                    cmd.ExecuteScalar());
                            }
                        }

                        string insertMealQuery = @"
                            INSERT INTO PlanMeals
                                (PlanID, MealID, DayOfWeek, MealType)
                            VALUES
                                (@PlanID, @MealID, @DayOfWeek, @MealType)";

                        foreach (var dayPair in dayMealMap)
                        {
                            foreach (var mealPair in dayPair.Value)
                            {
                                if (string.IsNullOrEmpty(mealPair.Value))
                                {
                                    continue;
                                }

                                int mealID;

                                if (!int.TryParse(
                                    mealPair.Value, out mealID))
                                {
                                    continue;
                                }

                                using (SqlCommand cmd = new SqlCommand(
                                    insertMealQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@PlanID", planID);

                                    cmd.Parameters.AddWithValue(
                                        "@MealID", mealID);

                                    cmd.Parameters.AddWithValue(
                                        "@DayOfWeek", dayPair.Key);

                                    cmd.Parameters.AddWithValue(
                                        "@MealType", mealPair.Key);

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

            return planID;
        }
    }
}