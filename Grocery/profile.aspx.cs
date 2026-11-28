using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

namespace Grocery
{
    public partial class profile : System.Web.UI.Page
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
                LoadProfileData();
            }
        }

        private void LoadProfileData()
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                // 1. Load FullName & Email from Users table
                string userQuery = @"
                    SELECT FullName, Email
                    FROM Users
                    WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(userQuery, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string fullName = dr["FullName"] != DBNull.Value ? dr["FullName"].ToString().Trim() : "User";
                            string email = dr["Email"] != DBNull.Value ? dr["Email"].ToString().Trim() : "";

                            string safeName = HttpUtility.HtmlEncode(fullName);
                            string safeEmail = HttpUtility.HtmlEncode(email);

                            litTopUserName.Text = safeName;
                            litHeaderName.Text = safeName;
                            litDisplayName.Text = safeName;
                            litDisplayEmail.Text = safeEmail;

                            txtEditName.Text = fullName;
                            txtEditEmail.Text = email;

                            // Compute 1-2 letter initials
                            string[] parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                            string initials = string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
                            litInitials.Text = string.IsNullOrEmpty(initials) ? "U" : HttpUtility.HtmlEncode(initials);
                        }
                    }
                }

                // 2. Load Profile Stats from SQL Server
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WeeklyPlans WHERE UserID = @UserID", con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;
                    litStatMealPlans.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM SavedGroceryLists WHERE UserID = @UserID", con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;
                    litStatSavedLists.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM SpecialMealRequests WHERE UserID = @UserID", con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;
                    litStatSpecialRequests.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }
            }
        }

        // =========================================
        // UPDATE NAME & EMAIL IN Users TABLE
        // =========================================
        protected void btnSaveProfileChanges_Click(object sender, EventArgs e)
        {
            string newName = txtEditName.Text.Trim();
            string newEmail = txtEditEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName))
            {
                LoadProfileData();
                KeepEditModeOpen();
                ShowAlert("Please enter your full name.");
                return;
            }

            if (string.IsNullOrWhiteSpace(newEmail) || !Regex.IsMatch(newEmail, @"^\S+@\S+\.\S+$"))
            {
                LoadProfileData();
                KeepEditModeOpen();
                ShowAlert("Please enter a valid email address.");
                return;
            }

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                // Check if another user already uses this email
                string checkEmailQuery = @"
                    SELECT COUNT(*)
                    FROM Users
                    WHERE LOWER(LTRIM(RTRIM(Email))) = LOWER(@Email)
                      AND UserID <> @UserID";

                using (SqlCommand checkCmd = new SqlCommand(checkEmailQuery, con))
                {
                    checkCmd.Parameters.Add("@Email", SqlDbType.VarChar, 150).Value = newEmail;
                    checkCmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;

                    int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (existingCount > 0)
                    {
                        LoadProfileData();
                        KeepEditModeOpen();
                        ShowAlert("An account with this email already exists.");
                        return;
                    }
                }

                // Update Users table
                string updateQuery = @"
                    UPDATE Users
                    SET FullName = @FullName,
                        Email = @Email
                    WHERE UserID = @UserID";

                using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                {
                    updateCmd.Parameters.Add("@FullName", SqlDbType.VarChar, 100).Value = newName;
                    updateCmd.Parameters.Add("@Email", SqlDbType.VarChar, 150).Value = newEmail;
                    updateCmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;

                    updateCmd.ExecuteNonQuery();
                }
            }

            // Keep Session updated
            Session["FullName"] = newName;
            Session["Email"] = newEmail;

            LoadProfileData();
            ShowAlert("Profile updated successfully!");
        }

        // =========================================
        // UPDATE PASSWORD IN Users TABLE
        // =========================================
        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string current = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirm = txtConfirmPassword.Text;

            LoadProfileData();

            if (string.IsNullOrEmpty(current) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirm))
            {
                ShowAlert("Please fill in all password fields.");
                return;
            }

            if (newPassword.Length < 6)
            {
                ShowAlert("New password must be at least 6 characters.");
                return;
            }

            if (newPassword != confirm)
            {
                ShowAlert("New password and confirm password do not match.");
                return;
            }

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                // Verify current password from Users table
                // (Note: Change 'Password' below to 'PasswordHash' if your column is named PasswordHash)
                string getPwdQuery = @"
                    SELECT Password
                    FROM Users
                    WHERE UserID = @UserID";

                string dbPassword = null;

                using (SqlCommand cmd = new SqlCommand(getPwdQuery, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        dbPassword = result.ToString();
                    }
                }

                if (dbPassword == null || dbPassword != current)
                {
                    ShowAlert("Current password is incorrect.");
                    return;
                }

                // Update password in Users table
                string updatePwdQuery = @"
                    UPDATE Users
                    SET Password = @NewPassword
                    WHERE UserID = @UserID";

                using (SqlCommand updateCmd = new SqlCommand(updatePwdQuery, con))
                {
                    updateCmd.Parameters.Add("@NewPassword", SqlDbType.VarChar, 255).Value = newPassword;
                    updateCmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserID;
                    updateCmd.ExecuteNonQuery();
                }
            }

            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";

            ShowAlert("Password changed successfully!");
        }

        private void KeepEditModeOpen()
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "keepEditOpen",
                "toggleProfileEdit(true);",
                true
            );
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