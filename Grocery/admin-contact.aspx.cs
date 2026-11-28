using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Grocery
{
    public partial class admin_contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMessages();
            }
        }

        private void LoadMessages()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MessageID", typeof(int));
            dt.Columns.Add("FullName", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Subject", typeof(string));
            dt.Columns.Add("MessageText", typeof(string));
            dt.Columns.Add("FormattedDate", typeof(string));

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT
                        MessageID,
                        FullName,
                        Email,
                        ISNULL(Subject, '(No Subject)') AS Subject,
                        MessageText,
                        SubmittedAt
                    FROM [dbo].[ContactMessages]
                    ORDER BY SubmittedAt DESC, MessageID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string dateStr = "-";
                        if (reader["SubmittedAt"] != DBNull.Value)
                        {
                            dateStr = Convert.ToDateTime(reader["SubmittedAt"]).ToString("dd MMM yyyy, hh:mm tt");
                        }

                        dt.Rows.Add(
                            Convert.ToInt32(reader["MessageID"]),
                            reader["FullName"].ToString().Trim(),
                            reader["Email"].ToString().Trim(),
                            reader["Subject"].ToString().Trim(),
                            reader["MessageText"].ToString().Trim(),
                            dateStr
                        );
                    }
                }
            }

            rptContactMessages.DataSource = dt;
            rptContactMessages.DataBind();
            phNoMessages.Visible = dt.Rows.Count == 0;
        }

        protected void rptContactMessages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteMessage")
            {
                int messageId = 0;
                int.TryParse(e.CommandArgument.ToString(), out messageId);

                if (messageId > 0)
                {
                    using (SqlConnection con = DatabaseHelper.GetConnection())
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM [dbo].[ContactMessages] WHERE MessageID = @MessageID", con))
                        {
                            cmd.Parameters.Add("@MessageID", SqlDbType.Int).Value = messageId;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                LoadMessages();
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "msgDeleted",
                    "showToast('Contact message deleted.', 'success');",
                    true
                );
            }
        }
    }
}