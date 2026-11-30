using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net.Mail;

namespace Grocery
{
    public partial class forgot_password : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSendReset_Click(object sender, EventArgs e)
        {
            form_error.Visible = false;
            form_success.Visible = false;

            string email = txtEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                form_error.InnerText = "Please enter your email address.";
                form_error.Visible = true;
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["GroceryTrackerDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                // 1. Check karein ki email database mein registered hai ya nahi
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@Email", email);

                int userExists = (int)checkCmd.ExecuteScalar();
                if (userExists == 0)
                {
                    form_error.InnerText = "No account found with this email address.";
                    form_error.Visible = true;
                    return;
                }

                // 2. Unique Reset Token aur 30 minute ki expiry save karein
                string token = Guid.NewGuid().ToString();
                DateTime expiry = DateTime.Now.AddMinutes(30);

                string updateQuery = "UPDATE Users SET ResetToken = @Token, ResetTokenExpiry = @Expiry WHERE Email = @Email";
                SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                updateCmd.Parameters.AddWithValue("@Token", token);
                updateCmd.Parameters.AddWithValue("@Expiry", expiry);
                updateCmd.Parameters.AddWithValue("@Email", email);
                updateCmd.ExecuteNonQuery();

                // 3. Reset Link banayein
                string resetLink = Request.Url.GetLeftPart(UriPartial.Authority) +
                                   ResolveUrl("~/reset-password.aspx?token=" + token);

                // 4. Gmail se Email bhejein
                try
                {
                    MailMessage mail = new MailMessage();
                    mail.To.Add(email);
                    mail.Subject = "Password Reset - Grocery Tracker";
                    mail.IsBodyHtml = true;
                    mail.Body = $@"
                        <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #dcebe1; border-radius: 12px; max-width: 500px;'>
                            <h2 style='color: #1f5d3a;'>Reset Your Password</h2>
                            <p>Hi,</p>
                            <p>We received a request to reset your Grocery Tracker password. Click the button below to set a new password (valid for 30 minutes):</p>
                            <p style='margin: 24px 0;'>
                                <a href='{resetLink}' style='background: #1f5d3a; color: #fff; padding: 12px 24px; text-decoration: none; border-radius: 8px; font-weight: bold;'>Reset Password</a>
                            </p>
                            <p style='color: #6b7280; font-size: 12px;'>If you didn't request this, you can safely ignore this email.</p>
                        </div>";

                    SmtpClient smtp = new SmtpClient();
                    smtp.Send(mail);

                    form_success.InnerText = "Password reset link has been sent to your email! Please check your inbox.";
                    form_success.Visible = true;
                    txtEmail.Text = "";
                }
                catch (Exception ex)
                {
                    form_error.InnerText = "Failed to send email: " + ex.Message;
                    form_error.Visible = true;
                }
            }
        }
    }
}