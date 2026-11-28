using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Grocery
{
    public partial class contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string name = TextBox1.Text.Trim();
            string email = TextBox2.Text.Trim();
            string subject = TextBox3.Text.Trim();
            string message = TextBox4.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(message))
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "contactValidation",
                    "showToast('Please fill in all fields.', 'error');",
                    true
                );
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string insertSql = @"
                        INSERT INTO [dbo].[ContactMessages]
                            ([FullName], [Email], [Subject], [MessageText], [SubmittedAt])
                        VALUES
                            (@FullName, @Email, @Subject, @MessageText, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(insertSql, con))
                    {
                        cmd.Parameters.Add("@FullName", SqlDbType.VarChar, 100).Value = name;
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;
                        cmd.Parameters.Add("@Subject", SqlDbType.VarChar, 200).Value = subject;
                        cmd.Parameters.Add("@MessageText", SqlDbType.VarChar, 1000).Value = message;

                        cmd.ExecuteNonQuery();
                    }
                }

                TextBox1.Text = "";
                TextBox2.Text = "";
                TextBox3.Text = "";
                TextBox4.Text = "";

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "contactSuccess",
                    "showToast('Thank you! Your message has been sent successfully.', 'success');",
                    true
                );
            }
            catch (Exception ex)
            {
                string safeMsg = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "contactError",
                    "showToast('Failed to send message: " + safeMsg + "', 'error');",
                    true
                );
            }
        }
    }
}