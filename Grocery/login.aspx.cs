
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.Script.Serialization;

namespace Grocery
{
    public partial class login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSignIn_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter email and password.");
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT UserID, FullName, Email
                                     FROM Users
                                     WHERE Email = @Email
                                     AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;
                        cmd.Parameters.Add("@Password", SqlDbType.VarChar, 100).Value = password;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = Convert.ToInt32(reader["UserID"]);
                                string fullName = reader["FullName"].ToString();
                                string userEmail = reader["Email"].ToString();

                                Session["UserID"] = userId;
                                Session["FullName"] = fullName;
                                Session["Email"] = userEmail;

                                var user = new
                                {
                                    id = userId,
                                    name = fullName,
                                    email = userEmail,
                                    role = "user"
                                };

                                JavaScriptSerializer serializer = new JavaScriptSerializer();
                                string userJson = serializer.Serialize(user);

                                string script = @"
                                    saveData('currentUser', " + userJson + @");
                                    window.location.href = 'dashboard.aspx';
                                ";

                                ClientScript.RegisterStartupScript(
                                    this.GetType(),
                                    "loginSuccess",
                                    script,
                                    true
                                );

                                return;
                            }
                        }
                    }
                }

                ShowError("Incorrect email or password.");
            }
            catch (Exception ex)
            {
                ShowError("Login Error: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            string safeMessage = HttpUtility.JavaScriptStringEncode(message, true);

            string script = @"
                var error = document.getElementById('form-error');
                if(error){
                    error.textContent = " + safeMessage + @";
                    error.style.display = 'block';
                }
            ";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                Guid.NewGuid().ToString(),
                script,
                true
            );
        }
    }
}
