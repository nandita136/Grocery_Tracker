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

            // Handle Admin Logout
            if (Request.QueryString["logout"] == "1")
            {
                Session.Remove("AdminEmail");
                Session.Remove("IsAdmin");
                Session.Remove("AdminID");
                Session.Abandon();
                Response.Redirect("admin-login.aspx", true);
                return;
            }

            // Check the exact Session keys set by admin-login.aspx.cs
            bool isAdminLoggedIn =
                (Session["IsAdmin"] != null && Convert.ToBoolean(Session["IsAdmin"])) ||
                Session["AdminEmail"] != null ||
                Session["AdminID"] != null;

            if (!isAdminLoggedIn)
            {
                Response.Redirect("admin-login.aspx", true);
                return;
            }
        }
    }
}
