USE ExpenseTrackerDb;
GO

IF OBJECT_ID('dbo.Users') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(64) NOT NULL, -- SHA256 hex
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID('dbo.Expenses') IS NULL
BEGIN
    CREATE TABLE dbo.Expenses (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        [Date] DATE NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        [Description] NVARCHAR(255) NULL,
        CONSTRAINT FK_Expenses_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
    );
END
GO

CREATE INDEX IX_Expenses_UserId_Date ON dbo.Expenses(UserId, [Date]);
GO
