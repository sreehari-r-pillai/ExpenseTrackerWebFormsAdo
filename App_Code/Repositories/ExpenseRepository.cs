using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ExpenseTrackerWebFormsAdo.Data;
using ExpenseTrackerWebFormsAdo.Models;

namespace ExpenseTrackerWebFormsAdo.Repositories
{
    public class ExpenseRepository
    {
        public IEnumerable<Expense> GetAll(int userId, DateTime? from = null, DateTime? to = null, string category = null)
        {
            var list = new List<Expense>();
            using (var con = Db.GetConnection())
            {
                var sql = "SELECT Id, UserId, [Date], Category, Amount, [Description] FROM dbo.Expenses WHERE UserId=@uid";
                if (from.HasValue) sql += " AND [Date] >= @from";
                if (to.HasValue) sql += " AND [Date] <= @to";
                if (!string.IsNullOrEmpty(category)) sql += " AND Category = @cat";
                sql += " ORDER BY [Date] DESC, Id DESC";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value);
                    if (to.HasValue) cmd.Parameters.AddWithValue("@to", to.Value);
                    if (!string.IsNullOrEmpty(category)) cmd.Parameters.AddWithValue("@cat", category);
                    con.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Expense
                            {
                                Id = r.GetInt32(0),
                                UserId = r.GetInt32(1),
                                Date = r.GetDateTime(2),
                                Category = r.GetString(3),
                                Amount = r.GetDecimal(4),
                                Description = r.IsDBNull(5) ? null : r.GetString(5)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public Expense GetById(int id, int userId)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand("SELECT Id, UserId, [Date], Category, Amount, [Description] FROM dbo.Expenses WHERE Id=@id AND UserId=@uid", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@uid", userId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Expense
                        {
                            Id = r.GetInt32(0),
                            UserId = r.GetInt32(1),
                            Date = r.GetDateTime(2),
                            Category = r.GetString(3),
                            Amount = r.GetDecimal(4),
                            Description = r.IsDBNull(5) ? null : r.GetString(5)
                        };
                    }
                }
            }
            return null;
        }

        public int Create(Expense e)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand("INSERT INTO dbo.Expenses (UserId, [Date], Category, Amount, [Description]) OUTPUT INSERTED.Id VALUES (@uid, @date, @cat, @amt, @desc)", con))
            {
                cmd.Parameters.AddWithValue("@uid", e.UserId);
                cmd.Parameters.AddWithValue("@date", e.Date);
                cmd.Parameters.AddWithValue("@cat", e.Category);
                cmd.Parameters.AddWithValue("@amt", e.Amount);
                cmd.Parameters.AddWithValue("@desc", (object)(e.Description ?? DBNull.Value));
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public bool Update(Expense e)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand("UPDATE dbo.Expenses SET [Date]=@date, Category=@cat, Amount=@amt, [Description]=@desc WHERE Id=@id AND UserId=@uid", con))
            {
                cmd.Parameters.AddWithValue("@date", e.Date);
                cmd.Parameters.AddWithValue("@cat", e.Category);
                cmd.Parameters.AddWithValue("@amt", e.Amount);
                cmd.Parameters.AddWithValue("@desc", (object)(e.Description ?? DBNull.Value));
                cmd.Parameters.AddWithValue("@id", e.Id);
                cmd.Parameters.AddWithValue("@uid", e.UserId);
                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool Delete(int id, int userId)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo.Expenses WHERE Id=@id AND UserId=@uid", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@uid", userId);
                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public IEnumerable<(string Category, decimal Total)> GetTotalsByCategory(int userId, DateTime? from = null, DateTime? to = null)
        {
            var list = new List<(string, decimal)>();
            using (var con = Db.GetConnection())
            {
                var sql = "SELECT Category, SUM(Amount) AS Total FROM dbo.Expenses WHERE UserId=@uid";
                if (from.HasValue) sql += " AND [Date] >= @from";
                if (to.HasValue) sql += " AND [Date] <= @to";
                sql += " GROUP BY Category ORDER BY Category";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value);
                    if (to.HasValue) cmd.Parameters.AddWithValue("@to", to.Value);
                    con.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add((r.GetString(0), r.GetDecimal(1)));
                        }
                    }
                }
            }
            return list;
        }

        public IEnumerable<(int Year, int Month, decimal Total)> GetTotalsByMonth(int userId)
        {
            var list = new List<(int, int, decimal)>();
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand(@"
                SELECT YEAR([Date]) AS Y, MONTH([Date]) AS M, SUM(Amount) AS Total
                FROM dbo.Expenses
                WHERE UserId=@uid
                GROUP BY YEAR([Date]), MONTH([Date])
                ORDER BY Y DESC, M DESC", con))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add((r.GetInt32(0), r.GetInt32(1), r.GetDecimal(2)));
                    }
                }
            }
            return list;
        }
    }
}
