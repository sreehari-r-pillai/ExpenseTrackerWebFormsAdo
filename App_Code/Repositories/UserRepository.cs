using System;
using System.Data.SqlClient;
using ExpenseTrackerWebFormsAdo.Data;
using ExpenseTrackerWebFormsAdo.Models;
using ExpenseTrackerWebFormsAdo.Security;

namespace ExpenseTrackerWebFormsAdo.Repositories
{
    public class UserRepository
    {
        public User GetByUsername(string username)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand("SELECT Id, Username, PasswordHash FROM dbo.Users WHERE Username = @u", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new User
                        {
                            Id = r.GetInt32(0),
                            Username = r.GetString(1),
                            PasswordHash = r.GetString(2)
                        };
                    }
                }
            }
            return null;
        }

        public bool Create(string username, string password)
        {
            var hash = AuthHelper.ToSha256Hex(password);
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand("INSERT INTO dbo.Users (Username, PasswordHash) VALUES (@u, @p)", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", hash);
                con.Open();
                try
                {
                    return cmd.ExecuteNonQuery() == 1;
                }
                catch (SqlException ex)
                {
                    // unique constraint violation likely
                    return false;
                }
            }
        }

        public bool ValidateCredentials(string username, string password)
        {
            var user = GetByUsername(username);
            if (user == null) return false;
            return string.Equals(user.PasswordHash, AuthHelper.ToSha256Hex(password), StringComparison.OrdinalIgnoreCase);
        }
    }
}
