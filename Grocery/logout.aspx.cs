using System;

namespace Grocery
{
    public partial class logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Request.QueryString["role"];

            Session.Clear();
            Session.Abandon();

            if (role == "admin")
            {
                Response.Redirect("admin-login.aspx");
            }
            else
            {
                Response.Redirect("login.aspx");
            }
        }
    }
}