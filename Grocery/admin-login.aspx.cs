using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace Grocery
{
    public partial class admin_login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnAdminSignIn_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string email = TextBox1.Text.Trim();
            string password = TextBox2.Text;

            if (email == "" || password == "")
            {
                lblError.Text = "Please enter email and password.";
                lblError.Visible = true;
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    string query = @"SELECT COUNT(*)
                                     FROM Admin
                                     WHERE Email = @Email
                                     AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100)
                            .Value = email;

                        cmd.Parameters.Add("@Password", SqlDbType.VarChar, 100)
                            .Value = password;

                        con.Open();

                        int result = Convert.ToInt32(cmd.ExecuteScalar());

                        if (result > 0)
                        {
                            Session["AdminEmail"] = email;
                            Session["IsAdmin"] = true;

                            string safeEmail =
                                HttpUtility.JavaScriptStringEncode(email, true);

                            string script = @"
                                var admin = {
                                    id: 1,
                                    name: 'Administrator',
                                    email: " + safeEmail + @",
                                    role: 'admin'
                                };

                                localStorage.setItem(
                                    'currentAdmin',
                                    JSON.stringify(admin)
                                );

                                window.location.href = 'admin-dashboard.aspx';
                            ";

                            ClientScript.RegisterStartupScript(
                                this.GetType(),
                                "adminLoginSuccess",
                                script,
                                true
                            );
                        }
                        else
                        {
                            lblError.Text = "Invalid email or password.";
                            lblError.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Database Error: " + ex.Message;
                lblError.Visible = true;
            }
        }
    }
}