using System.Configuration;
using System.Data.SqlClient;

namespace Grocery
{
    public class DatabaseHelper
    {
        public static SqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["GroceryTrackerDB"].ConnectionString;

            SqlConnection con = new SqlConnection(cs);

            return con;
        }

        public static string TestConnection()
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    return "Database connected successfully!";
                }
            }
            catch (System.Exception ex)
            {
                return "Connection failed: " + ex.Message;
            }
        }
    }
}