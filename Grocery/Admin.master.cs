using System;
using System.Web;
using System.Web.UI;

namespace Grocery
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent browser back-button caching after logout
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();

            // Block access if admin is not logged in
            bool isAdminLoggedIn =
                Session["AdminID"] != null ||
                (Session["Role"] != null && Session["Role"].ToString().Equals("Admin", StringComparison.OrdinalIgnoreCase));

            if (!isAdminLoggedIn)
            {
                Response.Redirect("login.aspx", true);
                return;
            }
        }
    }
}