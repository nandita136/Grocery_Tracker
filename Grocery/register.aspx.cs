using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace Grocery
{
    public partial class register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string name = TextBox1.Text.Trim();
            string email = TextBox2.Text.Trim();
            string password = TextBox3.Text;
            string confirmPassword = TextBox4.Text;

            // Validation
            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                ShowMessage("All fields are required.", false);
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                ShowMessage("Enter a valid email address.", false);
                return;
            }

            if (password.Length < 6)
            {
                ShowMessage("Password must be at least 6 characters.", false);
                return;
            }

            if (password != confirmPassword)
            {
                ShowMessage("Passwords do not match.", false);
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    // Check whether email already exists
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", email);

                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            ShowMessage("An account with this email already exists.", false);
                            return;
                        }
                    }

                    // Hash password before saving
                    string passwordHash = CreatePasswordHash(password);

                    // Insert new user
                    string insertQuery = @"INSERT INTO Users
                                         (FullName, Email, PasswordHash)
                                         VALUES
                                         (@FullName, @Email, @PasswordHash)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", name);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                        cmd.ExecuteNonQuery();
                    }
                }

                // Registration successful
                ShowMessage("Registration successful! Redirecting to login...", true);

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "redirectLogin",
                    "setTimeout(function(){ window.location.href='login.aspx'; }, 1500);",
                    true
                );
            }
            catch (Exception ex)
            {
                ShowMessage("Registration failed: " + ex.Message, false);
            }
        }

        // Display error or success message
        private void ShowMessage(string message, bool success)
        {
            string elementId = success ? "form-success" : "form-error";

            string safeMessage = message
                .Replace("\\", "\\\\")
                .Replace("'", "\\'")
                .Replace("\r", "")
                .Replace("\n", "\\n")
                .Replace("<", "\\u003c")
                .Replace(">", "\\u003e");

            string script = "var el = document.getElementById('" + elementId + "');" +
                            "if(el){" +
                            "el.textContent='" + safeMessage + "';" +
                            "el.style.display='block';" +
                            "}";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                Guid.NewGuid().ToString(),
                script,
                true
            );
        }

        // Password hashing
        private string CreatePasswordHash(string password)
        {
            byte[] salt = new byte[16];

            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(
                password, salt, 100000))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }
    }
}