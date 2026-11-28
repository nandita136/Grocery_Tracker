using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Grocery
{
    public partial class grocery_list : System.Web.UI.Page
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

        // =========================================
        // PAGE LOAD
        // =========================================

        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentUserID == 0)
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // Agar user ne logout karke dobara login kiya hai (naya session),
                // toh pichhle session ke unsaved active items clear kar dein.
                if (Session["GrocerySessionInitialized"] == null)
                {
                    ClearActiveGroceryItems();
                    Session["GrocerySessionInitialized"] = true;
                }

                BindGroceryItems();
            }
        }

        private void ClearActiveGroceryItems()
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string query = @"
                    DELETE FROM GroceryItems
                    WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = CurrentUserID;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // =========================================
        // LOAD GROCERY ITEMS
        // =========================================

        private void BindGroceryItems()
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT GroceryItemID,
                           ItemName,
                           Quantity,
                           Unit,
                           Category,
                           MealNames
                    FROM GroceryItems
                    WHERE UserID = @UserID
                    ORDER BY GroceryItemID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = CurrentUserID;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        rptGroceryItems.DataSource = dt;
                        rptGroceryItems.DataBind();

                        pnlEmpty.Visible = dt.Rows.Count == 0;
                    }
                }
            }
        }

        // =========================================
        // ADD ITEM
        // =========================================

        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            ClearModal();

            lblModalTitle.Text = "Add grocery item";

            txtQuantity.Text = "1";
            txtUnit.Text = "g";

            hfGroceryItemID.Value = "";

            OpenModal();
        }

        // =========================================
        // ADD OR UPDATE ITEM
        // =========================================

        protected void btnModalSave_Click(object sender, EventArgs e)
        {
            string itemName = txtItemName.Text.Trim();
            string unit = txtUnit.Text.Trim();
            string category = ddlCategory.SelectedValue;

            decimal quantity;

            if (string.IsNullOrWhiteSpace(itemName))
            {
                lblError.Text = "Please enter item name.";
                OpenModal();
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, out quantity)
                || quantity <= 0)
            {
                lblError.Text = "Please enter a valid quantity.";
                OpenModal();
                return;
            }

            if (string.IsNullOrWhiteSpace(unit))
            {
                lblError.Text = "Please enter unit.";
                OpenModal();
                return;
            }

            Session["GrocerySessionInitialized"] = true;

            bool isEditing =
                !string.IsNullOrWhiteSpace(hfGroceryItemID.Value);

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                if (isEditing)
                {
                    int itemID = Convert.ToInt32(
                        hfGroceryItemID.Value);

                    string query = @"
                        UPDATE GroceryItems
                        SET ItemName = @ItemName,
                            Quantity = @Quantity,
                            Unit = @Unit,
                            Category = @Category
                        WHERE GroceryItemID = @ID
                          AND UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 150)
                            .Value = itemName;

                        cmd.Parameters.Add("@Quantity", SqlDbType.Decimal)
                            .Value = quantity;

                        cmd.Parameters["@Quantity"].Precision = 10;
                        cmd.Parameters["@Quantity"].Scale = 2;

                        cmd.Parameters.Add("@Unit", SqlDbType.VarChar, 30)
                            .Value = unit;

                        cmd.Parameters.Add("@Category", SqlDbType.VarChar, 50)
                            .Value = category;

                        cmd.Parameters.Add("@ID", SqlDbType.Int)
                            .Value = itemID;

                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = CurrentUserID;

                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    string query = @"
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

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = CurrentUserID;

                        cmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 150)
                            .Value = itemName;

                        cmd.Parameters.Add("@Quantity", SqlDbType.Decimal)
                            .Value = quantity;

                        cmd.Parameters["@Quantity"].Precision = 10;
                        cmd.Parameters["@Quantity"].Scale = 2;

                        cmd.Parameters.Add("@Unit", SqlDbType.VarChar, 30)
                            .Value = unit;

                        cmd.Parameters.Add("@Category", SqlDbType.VarChar, 50)
                            .Value = category;

                        cmd.Parameters.Add("@MealNames", SqlDbType.NVarChar)
                            .Value = "";

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            BindGroceryItems();

            CloseModal();

            if (isEditing)
                ShowMessage("Item updated successfully!");
            else
                ShowMessage("Item added successfully!");
        }

        // =========================================
        // SAVED LIST BUTTON
        // =========================================

        public class SavedListViewModel
        {
            public int SavedListID { get; set; }
            public DateTime SavedAt { get; set; }
            public string SavedAtFormatted { get; set; }
            public int ItemCount => Items != null ? Items.Count : 0;
            public List<SavedItemViewModel> Items { get; set; }
        }

        public class SavedItemViewModel
        {
            public string ItemName { get; set; }
            public decimal Quantity { get; set; }
            public string Unit { get; set; }
            public string Category { get; set; }
        }

        protected void btnViewSavedLists_Click(object sender, EventArgs e)
        {
            LoadSavedLists();
            OpenSavedListsModal();
        }

        private void LoadSavedLists()
        {
            List<SavedListViewModel> savedLists = new List<SavedListViewModel>();

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string listQuery = @"
                    SELECT SavedListID, SavedAt
                    FROM SavedGroceryLists
                    WHERE UserID = @UserID
                    ORDER BY SavedAt DESC, SavedListID DESC";

                using (SqlCommand cmd = new SqlCommand(listQuery, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            savedLists.Add(new SavedListViewModel
                            {
                                SavedListID = Convert.ToInt32(dr["SavedListID"]),
                                SavedAt = Convert.ToDateTime(dr["SavedAt"]),
                                SavedAtFormatted = Convert.ToDateTime(dr["SavedAt"]).ToString("dd MMM yyyy, hh:mm tt"),
                                Items = new List<SavedItemViewModel>()
                            });
                        }
                    }
                }

                foreach (var list in savedLists)
                {
                    string itemQuery = @"
                        SELECT ItemName, Quantity, Unit, Category
                        FROM SavedGroceryListItems
                        WHERE SavedListID = @SavedListID
                        ORDER BY SavedListItemID";

                    using (SqlCommand cmd = new SqlCommand(itemQuery, con))
                    {
                        cmd.Parameters.Add("@SavedListID", SqlDbType.Int).Value = list.SavedListID;

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                list.Items.Add(new SavedItemViewModel
                                {
                                    ItemName = dr["ItemName"].ToString(),
                                    Quantity = dr["Quantity"] != DBNull.Value ? Convert.ToDecimal(dr["Quantity"]) : 0,
                                    Unit = dr["Unit"] != DBNull.Value ? dr["Unit"].ToString() : "",
                                    Category = dr["Category"] != DBNull.Value ? dr["Category"].ToString() : "Other"
                                });
                            }
                        }
                    }
                }
            }

            rptSavedLists.DataSource = savedLists;
            rptSavedLists.DataBind();
            pnlNoSavedLists.Visible = savedLists.Count == 0;
        }

        protected void rptSavedLists_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteSavedList")
            {
                int savedListID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string query = @"
                        DELETE FROM SavedGroceryLists
                        WHERE SavedListID = @ID
                          AND UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = savedListID;
                        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadSavedLists();
                OpenSavedListsModal();
                ShowMessage("Saved list deleted successfully!");
            }
        }

        private void OpenSavedListsModal()
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "OpenSavedListsModal",
                "openSavedListsModal();",
                true
            );
        }

        private void CloseSavedListsModal()
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "CloseSavedListsModal",
                "closeSavedListsModal();",
                true
            );
        }

        // =========================================
        // EDIT AND DELETE
        // =========================================

        protected void rptGroceryItems_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int itemID = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditItem")
            {
                LoadItemForEdit(itemID);
            }
            else if (e.CommandName == "DeleteItem")
            {
                DeleteItem(itemID);

                BindGroceryItems();

                ShowMessage("Item deleted successfully!");
            }
        }

        // =========================================
        // LOAD ITEM FOR EDIT
        // =========================================

        private void LoadItemForEdit(int itemID)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT ItemName,
                           Quantity,
                           Unit,
                           Category
                    FROM GroceryItems
                    WHERE GroceryItemID = @ID
                      AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int)
                        .Value = itemID;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = CurrentUserID;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hfGroceryItemID.Value = itemID.ToString();

                            txtItemName.Text = dr["ItemName"].ToString();
                            txtQuantity.Text = dr["Quantity"].ToString();
                            txtUnit.Text = dr["Unit"].ToString();

                            string category =
                                dr["Category"].ToString();

                            if (ddlCategory.Items.FindByValue(category) != null)
                            {
                                ddlCategory.SelectedValue = category;
                            }
                            else
                            {
                                ddlCategory.SelectedValue = "Other";
                            }

                            lblModalTitle.Text = "Edit grocery item";
                            lblError.Text = "";

                            OpenModal();
                        }
                    }
                }
            }
        }

        // =========================================
        // DELETE ITEM
        // =========================================

        private void DeleteItem(int itemID)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = @"
                    DELETE FROM GroceryItems
                    WHERE GroceryItemID = @ID
                      AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int)
                        .Value = itemID;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = CurrentUserID;

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // =========================================
        // SAVE GROCERY LIST
        // Copy to Saved Lists and clear active list
        // =========================================

        protected void btnSaveGroceryList_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string countQuery = @"
                            SELECT COUNT(*)
                            FROM GroceryItems
                            WHERE UserID = @UserID";

                        int itemCount;

                        using (SqlCommand cmd = new SqlCommand(
                            countQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                .Value = CurrentUserID;

                            itemCount = Convert.ToInt32(
                                cmd.ExecuteScalar());
                        }

                        if (itemCount == 0)
                        {
                            transaction.Rollback();

                            BindGroceryItems();

                            ShowMessage("Your grocery list is empty!");
                            return;
                        }

                        // 1. Create saved list header
                        string headerQuery = @"
                            INSERT INTO SavedGroceryLists (UserID)
                            VALUES (@UserID);

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int savedListID;

                        using (SqlCommand cmd = new SqlCommand(
                            headerQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                .Value = CurrentUserID;

                            savedListID = Convert.ToInt32(
                                cmd.ExecuteScalar());
                        }

                        // 2. Copy active grocery items into saved list
                        string copyQuery = @"
                            INSERT INTO SavedGroceryListItems
                            (
                                SavedListID,
                                ItemName,
                                Quantity,
                                Unit,
                                Category,
                                MealNames
                            )
                            SELECT
                                @SavedListID,
                                ItemName,
                                Quantity,
                                Unit,
                                Category,
                                MealNames
                            FROM GroceryItems
                            WHERE UserID = @UserID";

                        using (SqlCommand cmd = new SqlCommand(
                            copyQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@SavedListID", SqlDbType.Int)
                                .Value = savedListID;

                            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                .Value = CurrentUserID;

                            cmd.ExecuteNonQuery();
                        }

                        // 3. Clear active GroceryItems so the current list becomes empty
                        string clearActiveQuery = @"
                            DELETE FROM GroceryItems
                            WHERE UserID = @UserID";

                        using (SqlCommand cmd = new SqlCommand(
                            clearActiveQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                .Value = CurrentUserID;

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

            BindGroceryItems();

            ShowMessage("Grocery list saved successfully!");
        }

        // =========================================
        // TRANSFER SUGGESTIONS INTO GROCERY ITEMS
        // =========================================

        protected void btnTransferSuggestions_Click(object sender, EventArgs e)
        {
            string json = hfSuggestions.Value;

            if (string.IsNullOrWhiteSpace(json))
            {
                BindGroceryItems();
                ShowMessage("No suggestion data received!");
                return;
            }

            Session["GrocerySessionInitialized"] = true;

            try
            {
                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                List<Dictionary<string, object>> suggestions =
                    serializer.Deserialize<List<Dictionary<string, object>>>(json);

                if (suggestions == null || suggestions.Count == 0)
                {
                    BindGroceryItems();
                    ShowMessage("No grocery suggestions received.");
                    return;
                }

                int transferredCount = 0;

                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            foreach (Dictionary<string, object> suggestion
                                in suggestions)
                            {
                                string itemName = GetSuggestionValue(
                                    suggestion,
                                    "itemName",
                                    "IngredientName");

                                string unit = GetSuggestionValue(
                                    suggestion,
                                    "unit",
                                    "Unit");

                                string category = GetSuggestionValue(
                                    suggestion,
                                    "category",
                                    "Category");

                                string mealNames =
                                    GetSuggestionMeals(suggestion);

                                decimal quantity;

                                if (string.IsNullOrWhiteSpace(itemName))
                                    continue;

                                if (!TryGetSuggestionQuantity(
                                    suggestion, out quantity))
                                    continue;

                                if (quantity <= 0)
                                    continue;

                                itemName = itemName.Trim();

                                if (string.IsNullOrWhiteSpace(unit))
                                    unit = "";

                                if (string.IsNullOrWhiteSpace(category))
                                    category = "Other";

                                // Find matching existing ingredient

                                string findQuery = @"
                                    SELECT TOP 1
                                        GroceryItemID,
                                        Quantity,
                                        MealNames
                                    FROM GroceryItems
                                    WHERE UserID = @UserID
                                      AND LOWER(ItemName) = LOWER(@ItemName)
                                      AND LOWER(ISNULL(Unit,'')) = LOWER(@Unit)";

                                int existingID = 0;
                                decimal existingQuantity = 0;
                                string existingMeals = "";

                                using (SqlCommand cmd = new SqlCommand(
                                    findQuery, con, transaction))
                                {
                                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                        .Value = CurrentUserID;

                                    cmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 150)
                                        .Value = itemName;

                                    cmd.Parameters.Add("@Unit", SqlDbType.VarChar, 30)
                                        .Value = unit;

                                    using (SqlDataReader dr =
                                        cmd.ExecuteReader())
                                    {
                                        if (dr.Read())
                                        {
                                            existingID = Convert.ToInt32(
                                                dr["GroceryItemID"]);

                                            existingQuantity =
                                                Convert.ToDecimal(
                                                    dr["Quantity"]);

                                            existingMeals =
                                                dr["MealNames"] == DBNull.Value
                                                ? ""
                                                : dr["MealNames"].ToString();
                                        }
                                    }
                                }

                                // Update existing ingredient

                                if (existingID > 0)
                                {
                                    string updateQuery = @"
                                        UPDATE GroceryItems
                                        SET Quantity = @Quantity,
                                            MealNames = @MealNames
                                        WHERE GroceryItemID = @ID
                                          AND UserID = @UserID";

                                    using (SqlCommand cmd = new SqlCommand(
                                        updateQuery, con, transaction))
                                    {
                                        cmd.Parameters.Add(
                                            "@Quantity", SqlDbType.Decimal)
                                            .Value = existingQuantity + quantity;

                                        cmd.Parameters["@Quantity"].Precision = 10;
                                        cmd.Parameters["@Quantity"].Scale = 2;

                                        cmd.Parameters.Add(
                                            "@MealNames", SqlDbType.NVarChar)
                                            .Value = MergeMealNames(
                                                existingMeals, mealNames);

                                        cmd.Parameters.Add(
                                            "@ID", SqlDbType.Int)
                                            .Value = existingID;

                                        cmd.Parameters.Add(
                                            "@UserID", SqlDbType.Int)
                                            .Value = CurrentUserID;

                                        int rows = cmd.ExecuteNonQuery();

                                        if (rows > 0)
                                            transferredCount++;
                                    }
                                }
                                else
                                {
                                    // Insert new ingredient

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

                                    using (SqlCommand cmd = new SqlCommand(
                                        insertQuery, con, transaction))
                                    {
                                        cmd.Parameters.Add(
                                            "@UserID", SqlDbType.Int)
                                            .Value = CurrentUserID;

                                        cmd.Parameters.Add(
                                            "@ItemName", SqlDbType.VarChar, 150)
                                            .Value = itemName;

                                        cmd.Parameters.Add(
                                            "@Quantity", SqlDbType.Decimal)
                                            .Value = quantity;

                                        cmd.Parameters["@Quantity"].Precision = 10;
                                        cmd.Parameters["@Quantity"].Scale = 2;

                                        cmd.Parameters.Add(
                                            "@Unit", SqlDbType.VarChar, 30)
                                            .Value = unit;

                                        cmd.Parameters.Add(
                                            "@Category", SqlDbType.VarChar, 50)
                                            .Value = category;

                                        cmd.Parameters.Add(
                                            "@MealNames", SqlDbType.NVarChar)
                                            .Value = mealNames;

                                        int rows = cmd.ExecuteNonQuery();

                                        if (rows > 0)
                                            transferredCount++;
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

                BindGroceryItems();

                if (transferredCount == 0)
                {
                    ShowMessage(
                        "No ingredients were inserted. " +
                        "Please check suggestion data and quantities.");
                }
                else
                {
                    ShowMessage(
                        transferredCount +
                        " ingredients successfully added to grocery list!");
                }
            }
            catch (Exception ex)
            {
                BindGroceryItems();

                ShowMessage(
                    "Unable to transfer suggestions: " + ex.Message);
            }
        }

        // =========================================
        // GET SUGGESTION VALUE
        // =========================================

        private string GetSuggestionValue(
            Dictionary<string, object> data,
            string key1,
            string key2)
        {
            object value;

            if (TryGetDictionaryValue(data, key1, out value)
                && value != null)
            {
                return Convert.ToString(
                    value, CultureInfo.InvariantCulture);
            }

            if (TryGetDictionaryValue(data, key2, out value)
                && value != null)
            {
                return Convert.ToString(
                    value, CultureInfo.InvariantCulture);
            }

            return "";
        }

        // =========================================
        // GET QUANTITY SAFELY
        // =========================================

        private bool TryGetSuggestionQuantity(
            Dictionary<string, object> suggestion,
            out decimal quantity)
        {
            quantity = 0;

            object value;

            if (!TryGetDictionaryValue(
                suggestion, "quantity", out value)
                && !TryGetDictionaryValue(
                suggestion, "Quantity", out value))
            {
                return false;
            }

            if (value == null)
                return false;

            try
            {
                if (value is decimal
                    || value is double
                    || value is float
                    || value is int
                    || value is long)
                {
                    quantity = Convert.ToDecimal(
                        value, CultureInfo.InvariantCulture);

                    return true;
                }

                string text = Convert.ToString(value);

                if (decimal.TryParse(
                    text,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out quantity))
                {
                    return true;
                }

                return decimal.TryParse(
                    text,
                    NumberStyles.Any,
                    CultureInfo.CurrentCulture,
                    out quantity);
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // DICTIONARY LOOKUP
        // =========================================

        private bool TryGetDictionaryValue(
            Dictionary<string, object> data,
            string key,
            out object value)
        {
            value = null;

            if (data == null)
                return false;

            if (data.ContainsKey(key))
            {
                value = data[key];
                return true;
            }

            foreach (KeyValuePair<string, object> entry in data)
            {
                if (string.Equals(
                    entry.Key,
                    key,
                    StringComparison.OrdinalIgnoreCase))
                {
                    value = entry.Value;
                    return true;
                }
            }

            return false;
        }

        // =========================================
        // GET MEAL NAMES
        // =========================================

        private string GetSuggestionMeals(
            Dictionary<string, object> suggestion)
        {
            object value;

            if (!TryGetDictionaryValue(
                suggestion, "mealNames", out value)
                && !TryGetDictionaryValue(
                suggestion, "MealNames", out value))
            {
                return "";
            }

            if (value == null)
                return "";

            if (value is string)
                return value.ToString();

            IEnumerable values = value as IEnumerable;

            if (values != null)
            {
                List<string> names = new List<string>();

                foreach (object name in values)
                {
                    if (name != null
                        && !string.IsNullOrWhiteSpace(name.ToString()))
                    {
                        names.Add(name.ToString().Trim());
                    }
                }

                return string.Join(", ", names);
            }

            return value.ToString();
        }

        // =========================================
        // MERGE MEAL NAMES
        // =========================================

        private string MergeMealNames(
            string oldNames,
            string newNames)
        {
            List<string> meals = new List<string>();

            AddMealNames(meals, oldNames);
            AddMealNames(meals, newNames);

            return string.Join(", ", meals);
        }

        // =========================================
        // ADD UNIQUE MEAL NAMES
        // =========================================

        private void AddMealNames(
            List<string> meals,
            string names)
        {
            if (string.IsNullOrWhiteSpace(names))
                return;

            string[] splitNames = names.Split(',');

            foreach (string name in splitNames)
            {
                string clean = name.Trim();

                bool exists = false;

                foreach (string existing in meals)
                {
                    if (string.Equals(
                        existing,
                        clean,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }

                if (clean != "" && !exists)
                {
                    meals.Add(clean);
                }
            }
        }

        // =========================================
        // MODAL HELPERS
        // =========================================

        private void ClearModal()
        {
            hfGroceryItemID.Value = "";

            txtItemName.Text = "";

            txtQuantity.Text = "1";

            txtUnit.Text = "g";

            ddlCategory.SelectedIndex = 0;

            lblError.Text = "";
        }

        private void OpenModal()
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "OpenGroceryModal",
                "openGroceryModal();",
                true
            );
        }

        private void CloseModal()
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "CloseGroceryModal",
                "closeGroceryModal();",
                true
            );
        }

        // =========================================
        // MESSAGE
        // =========================================

        private void ShowMessage(string message)
        {
            string safeMessage =
                message.Replace("\\", "\\\\")
                      .Replace("'", "\\'")
                      .Replace("\r", "")
                      .Replace("\n", "");

            ClientScript.RegisterStartupScript(
                this.GetType(),
                Guid.NewGuid().ToString(),
                "alert('" + safeMessage + "');",
                true
            );
        }
    }
}