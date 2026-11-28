using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace Grocery
{
    public partial class admin_special : Page
    {
        public class RequestDto
        {
            public int id { get; set; }
            public int userId { get; set; }
            public string userName { get; set; }
            public string userEmail { get; set; }
            public string requestedMeal { get; set; }
            public string occasion { get; set; }
            public int people { get; set; }
            public string requestDate { get; set; }
            public string status { get; set; }
            public string rejectionReason { get; set; }
        }

        public class AcceptMealIngredientDto
        {
            public string name { get; set; }
            public decimal baseQty { get; set; }
            public string unit { get; set; }
            public string category { get; set; }
        }

        public class AcceptMealPayloadDto
        {
            public int requestId { get; set; }
            public string name { get; set; }
            public string type { get; set; }
            public string category { get; set; }
            public int baseServings { get; set; }
            public List<AcceptMealIngredientDto> ingredients { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadRequests();
            }
        }

        // Ensure RejectionReason column and Status constraint support Accepted & Rejected
        private void EnsureSchemaReady(SqlConnection con)
        {
            string schemaSql = @"
                IF NOT EXISTS (
                    SELECT 1
                    FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_NAME = 'SpecialMealRequests'
                      AND COLUMN_NAME = 'RejectionReason'
                )
                BEGIN
                    ALTER TABLE [dbo].[SpecialMealRequests]
                    ADD [RejectionReason] VARCHAR(500) NULL;
                END;

                IF EXISTS (
                    SELECT 1
                    FROM sys.check_constraints
                    WHERE name = 'CK_SpecialMealRequests_Status'
                )
                BEGIN
                    ALTER TABLE [dbo].[SpecialMealRequests]
                    DROP CONSTRAINT [CK_SpecialMealRequests_Status];

                    ALTER TABLE [dbo].[SpecialMealRequests]
                    ADD CONSTRAINT [CK_SpecialMealRequests_Status]
                    CHECK ([Status] IN ('Pending', 'Accepted', 'Approved', 'Rejected'));
                END;";

            using (SqlCommand cmd = new SqlCommand(schemaSql, con))
            {
                cmd.ExecuteNonQuery();
            }
        }

        // =========================================
        // 1. LOAD ALL USER REQUESTS FROM SQL SERVER
        // =========================================
        private void LoadRequests()
        {
            List<RequestDto> list = new List<RequestDto>();

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    EnsureSchemaReady(con);

                    string query = @"
                        SELECT
                            R.RequestID,
                            R.UserID,
                            ISNULL(U.FullName, 'User') AS FullName,
                            ISNULL(U.Email, '') AS Email,
                            R.RequestedMealName,
                            R.Occasion,
                            R.NumberOfMembers,
                            R.RequestDate,
                            CASE WHEN R.Status = 'Approved' THEN 'Accepted' ELSE R.Status END AS Status,
                            R.RejectionReason
                        FROM SpecialMealRequests R
                        LEFT JOIN Users U ON R.UserID = U.UserID
                        ORDER BY
                            CASE WHEN R.Status = 'Pending' THEN 0 ELSE 1 END,
                            R.RequestDate DESC,
                            R.RequestID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dateStr = "-";
                            if (reader["RequestDate"] != DBNull.Value)
                            {
                                dateStr = Convert.ToDateTime(reader["RequestDate"]).ToString("dd MMM yyyy");
                            }

                            list.Add(new RequestDto
                            {
                                id = Convert.ToInt32(reader["RequestID"]),
                                userId = Convert.ToInt32(reader["UserID"]),
                                userName = reader["FullName"].ToString().Trim(),
                                userEmail = reader["Email"].ToString().Trim(),
                                requestedMeal = reader["RequestedMealName"] != DBNull.Value ? reader["RequestedMealName"].ToString().Trim() : "",
                                occasion = reader["Occasion"] != DBNull.Value ? reader["Occasion"].ToString().Trim() : "",
                                people = reader["NumberOfMembers"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfMembers"]) : 1,
                                requestDate = dateStr,
                                status = reader["Status"] != DBNull.Value ? reader["Status"].ToString().Trim() : "Pending",
                                rejectionReason = reader["RejectionReason"] != DBNull.Value ? reader["RejectionReason"].ToString().Trim() : ""
                            });
                        }
                    }
                }

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                hfRequestsJson.Value = serializer.Serialize(list);
            }
            catch (Exception ex)
            {
                hfRequestsJson.Value = "[]";
                ShowAlert("Unable to load special meal requests.\n\n" + ex.Message);
            }
        }

        // =========================================
        // 2. REJECT REQUEST WITH REASON
        // =========================================
        protected void btnRejectRequestDB_Click(object sender, EventArgs e)
        {
            try
            {
                int requestId = 0;
                int.TryParse(hfRejectRequestID.Value, out requestId);
                string reason = (hfRejectReason.Value ?? "").Trim();

                if (requestId <= 0)
                {
                    LoadRequests();
                    ShowAlert("Invalid request ID.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(reason))
                {
                    LoadRequests();
                    ShowAlert("Please provide a rejection reason.");
                    return;
                }

                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    EnsureSchemaReady(con);

                    string updateQuery = @"
                        UPDATE SpecialMealRequests
                        SET Status = 'Rejected',
                            RejectionReason = @RejectionReason
                        WHERE RequestID = @RequestID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.Add("@RejectionReason", SqlDbType.VarChar, 500).Value = reason;
                        cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;
                        cmd.ExecuteNonQuery();
                    }
                }

                Response.Redirect("admin-special-meals.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                LoadRequests();
                ShowAlert("Unable to reject request.\n\n" + ex.Message);
            }
        }

        // =========================================
        // 3. ACCEPT REQUEST -> ADD TO Meals & MealIngredients -> UPDATE Status = 'Accepted'
        // =========================================
        protected void btnAcceptAndAddMealDB_Click(object sender, EventArgs e)
        {
            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                AcceptMealPayloadDto payload = serializer.Deserialize<AcceptMealPayloadDto>(hfAcceptMealPayload.Value);

                if (payload == null || payload.requestId <= 0)
                {
                    LoadRequests();
                    ShowAlert("Invalid request data.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(payload.name) ||
                    string.IsNullOrWhiteSpace(payload.type) ||
                    string.IsNullOrWhiteSpace(payload.category) ||
                    payload.baseServings <= 0)
                {
                    LoadRequests();
                    ShowAlert("Please fill all meal details properly.");
                    return;
                }

                if (payload.ingredients == null)
                {
                    payload.ingredients = new List<AcceptMealIngredientDto>();
                }

                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    EnsureSchemaReady(con);

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insert new meal into Meals table
                            string insertMealQuery = @"
                                INSERT INTO Meals (MealName, MealType, Category, BaseServing)
                                OUTPUT INSERTED.MealID
                                VALUES (@MealName, @MealType, @Category, @BaseServing)";

                            int newMealId = 0;

                            using (SqlCommand cmd = new SqlCommand(insertMealQuery, con, transaction))
                            {
                                cmd.Parameters.Add("@MealName", SqlDbType.VarChar, 100).Value = payload.name.Trim();
                                cmd.Parameters.Add("@MealType", SqlDbType.VarChar, 30).Value = payload.type.Trim();
                                cmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = payload.category.Trim();
                                cmd.Parameters.Add("@BaseServing", SqlDbType.Int).Value = payload.baseServings;

                                newMealId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // 2. Insert ingredients into MealIngredients table
                            foreach (var ing in payload.ingredients)
                            {
                                if (ing == null || string.IsNullOrWhiteSpace(ing.name))
                                    continue;

                                string insertIngQuery = @"
                                    INSERT INTO MealIngredients
                                        (MealID, IngredientName, Quantity, Unit, IngredientCategory)
                                    VALUES
                                        (@MealID, @IngredientName, @Quantity, @Unit, @IngredientCategory)";

                                using (SqlCommand cmd = new SqlCommand(insertIngQuery, con, transaction))
                                {
                                    cmd.Parameters.Add("@MealID", SqlDbType.Int).Value = newMealId;
                                    cmd.Parameters.Add("@IngredientName", SqlDbType.VarChar, 100).Value = ing.name.Trim();

                                    SqlParameter qtyParam = cmd.Parameters.Add("@Quantity", SqlDbType.Decimal);
                                    qtyParam.Precision = 10;
                                    qtyParam.Scale = 2;
                                    qtyParam.Value = ing.baseQty;

                                    cmd.Parameters.Add("@Unit", SqlDbType.VarChar, 20).Value = (ing.unit ?? "").Trim();
                                    cmd.Parameters.Add("@IngredientCategory", SqlDbType.VarChar, 50).Value =
                                        string.IsNullOrWhiteSpace(ing.category) ? "Other" : ing.category.Trim();

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // 3. Mark SpecialMealRequests row as Accepted
                            string updateReqQuery = @"
                                UPDATE SpecialMealRequests
                                SET Status = 'Accepted',
                                    RejectionReason = NULL
                                WHERE RequestID = @RequestID";

                            using (SqlCommand cmd = new SqlCommand(updateReqQuery, con, transaction))
                            {
                                cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = payload.requestId;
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

                Response.Redirect("admin-special-meals.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                LoadRequests();
                ShowAlert("Unable to accept request and add meal.\n\n" + ex.Message);
            }
        }

        private void ShowAlert(string message)
        {
            string safe = message
                .Replace("\\", "\\\\")
                .Replace("'", "\\'")
                .Replace("\r", "")
                .Replace("\n", "\\n");

            ClientScript.RegisterStartupScript(
                this.GetType(),
                Guid.NewGuid().ToString(),
                "alert('" + safe + "');",
                true
            );
        }
    }
}