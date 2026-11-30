using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Grocery
{
    public partial class reset_password : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["GroceryTrackerDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string token = Request.QueryString["token"];
                if (string.IsNullOrEmpty(token) || !IsValidToken(token))
                {
                    pnlReset.Visible = false;
                    form_error.InnerText = "Invalid or expired password reset link.";
                    form_error.Visible = true;
                }
            }
        }

        private bool IsValidToken(string token)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE ResetToken = @Token AND ResetTokenExpiry > @Now";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Token", token);
                cmd.Parameters.AddWithValue("@Now", DateTime.Now);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        protected void btnUpdatePass_Click(object sender, EventArgs e)
        {
            string token = Request.QueryString["token"];
            string newPass = txtNewPass.Text.Trim();
            string confirmPass = txtConfirmPass.Text.Trim();

            if (string.IsNullOrEmpty(newPass) || newPass != confirmPass)
            {
                form_error.InnerText = "Passwords do not match or are empty.";
                form_error.Visible = true;
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                string updateQuery = @"UPDATE Users 
                                       SET Password = @Password, ResetToken = NULL, ResetTokenExpiry = NULL 
                                       WHERE ResetToken = @Token AND ResetTokenExpiry > @Now";
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@Password", newPass);
                cmd.Parameters.AddWithValue("@Token", token);
                cmd.Parameters.AddWithValue("@Now", DateTime.Now);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    pnlReset.Visible = false;
                    form_error.Visible = false;
                    form_success.InnerText = "Password updated successfully! You can now sign in.";
                    form_success.Visible = true;
                }
                else
                {
                    form_error.InnerText = "Reset link has expired. Please request a new one.";
                    form_error.Visible = true;
                }
            }
        }
    }
}