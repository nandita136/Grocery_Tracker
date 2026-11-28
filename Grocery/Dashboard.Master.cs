using System;
using System.Web;
using System.Web.UI;

namespace Grocery
{
    public partial class Dashboard : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Logout ke baad browser ka Back button dabane par purana page na khule
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();

            // Agar user login nahi hai toh seedha login.aspx par bhej do
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx", true);
                return;
            }
        }
    }
}