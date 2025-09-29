using System.Configuration;
using System.Data.SqlClient;

namespace ExpenseTrackerWebFormsAdo.Data
{
    public static class Db
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["ExpenseDb"].ConnectionString);
        }
    }
}
