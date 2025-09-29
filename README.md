# Expense Tracker (ASP.NET Web Forms + ADO.NET + SQL Server LocalDB)

A simple, responsive expense tracker built with **ASP.NET Web Forms (C#)**, **Bootstrap 5**, and **ADO.NET** (no ORM).  
Backed by **SQL Server LocalDB**. Includes SQL scripts and seed data.

## Features
- User Registration & Login (Forms Authentication; passwords hashed with SHA-256)
- Add, Edit, Delete Expenses (Date, Category, Amount, Description)
- Filter by Date Range & Category
- Summaries:
  - Totals by Category (with date filters)
  - Totals by Month
- Responsive UI via Bootstrap 5
- Pure ADO.NET for all CRUD operations
- SQL scripts included under `/Database`
- Clean project structure (Web Forms pages, App_Code, App_Data, Database)

## Tech
- ASP.NET Web Forms on .NET Framework 4.7.2
- SQL Server LocalDB (`(LocalDB)\MSSQLLocalDB`)
- Bootstrap 5 (via CDN)

## Quick Start (Local)
1. **Create DB & Tables**
   - Open **SQL Server Management Studio (SSMS)** or `sqlcmd` against your LocalDB instance.
   - Run in order:
     - `Database/01_create_db.sql`
     - `Database/02_create_tables.sql`
     - `Database/03_seed_data.sql` (creates user `demo` / password `demo123` and sample expenses)
2. **Configure Connection String**
   - `Web.config` has a default connection string named `ExpenseDb` for LocalDB/ExpenseTrackerDb.
   - If needed, change the server/instance or database name.
3. **Open & Run**
   - Open `ExpenseTrackerWebFormsAdo.sln` in Visual Studio (2019/2022) **or** open the `.csproj` directly.
   - Press F5 (IIS Express). The login page is at `/Auth/Login.aspx`.
4. **Login**
   - Use **demo / demo123** (or register a new user).

## Project Structure
```
/App_Code
  /Repositories
    ExpenseRepository.cs
    UserRepository.cs
  /Security
    AuthHelper.cs
  Db.cs
  Models.cs
/App_Data
/Content
/Scripts
/Auth
  Login.aspx (+ .cs)
  Register.aspx (+ .cs)
/Expenses
  Expenses.aspx (+ .cs)
  EditExpense.aspx (+ .cs)
/Reports
  Summary.aspx (+ .cs)
/Database
  01_create_db.sql
  02_create_tables.sql
  03_seed_data.sql
Default.aspx (+ .cs)
Global.asax (+ .cs)
Web.config
README.md
```
### Notes
- **Security**: This is a teaching/demo app. For production, consider stronger password policies, HTTPS, CSRF defenses, validation summaries, and parameter whitelisting.
- **Categories**: Free-text by design; you can normalize to a `Categories` table if preferred.
- **Bootstrap**: Project uses CDN for Bootstrap and jQuery (placeholders also included under `/Content` and `/Scripts`).

## ADO.NET Highlights
- Uses `SqlConnection`, `SqlCommand`, `SqlDataReader`.
- Parameterized queries for CRUD to prevent SQL injection.
- No Entity Framework or any ORM.

## License
MIT
