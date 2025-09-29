USE ExpenseTrackerDb;
GO

-- Seed a demo user: username 'demo', password 'demo123'
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'demo')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash)
    VALUES ('demo', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', 'demo123'), 2));
END
GO

DECLARE @UserId INT = (SELECT Id FROM dbo.Users WHERE Username = 'demo');

-- Seed expenses
IF NOT EXISTS (SELECT 1 FROM dbo.Expenses WHERE UserId = @UserId)
BEGIN
    INSERT INTO dbo.Expenses (UserId, [Date], Category, Amount, [Description]) VALUES
    (@UserId, DATEADD(DAY, -5, CAST(GETDATE() AS DATE)), 'Food', 250.00, 'Lunch'),
    (@UserId, DATEADD(DAY, -4, CAST(GETDATE() AS DATE)), 'Transport', 120.00, 'Cab'),
    (@UserId, DATEADD(DAY, -3, CAST(GETDATE() AS DATE)), 'Groceries', 980.50, 'Weekly groceries'),
    (@UserId, DATEADD(DAY, -2, CAST(GETDATE() AS DATE)), 'Entertainment', 450.00, 'Movie night'),
    (@UserId, DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), 'Bills', 1500.00, 'Electricity bill');
END
GO
