-- Create database (run in SQL Server / LocalDB context, not inside the DB)
IF DB_ID('ExpenseTrackerDb') IS NULL
BEGIN
    CREATE DATABASE ExpenseTrackerDb;
END
GO
