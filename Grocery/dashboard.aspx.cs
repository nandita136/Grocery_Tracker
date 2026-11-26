using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Grocery
{
    public partial class dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Logout handling
            if (Request.QueryString["logout"] == "1")
            {
                Session.Clear();
                Session.Abandon();

                string script = @"
                    localStorage.removeItem('currentUser');
                    localStorage.removeItem('rememberUser');
                    window.location.href = 'login.aspx';
                ";

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "logout",
                    script,
                    true
                );

                return;
            }

            // Check whether user is logged in
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }
        }
    }
}