
# 💰 Expense Tracker (ASP.NET Web Forms + ADO.NET + SQL Server LocalDB)

[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-blue)](https://dotnet.microsoft.com/)
[![ASP.NET](https://img.shields.io/badge/ASP.NET-WebForms-lightgrey)](https://learn.microsoft.com/en-us/aspnet/web-forms/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-red)](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3)](https://getbootstrap.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A simple, responsive **Expense Tracker** built with **ASP.NET Web Forms (C#)**, **ADO.NET**, and **Bootstrap 5**.  
Backed by **SQL Server LocalDB**. Includes **SQL scripts & seed data** to get started quickly.

---

## ✨ Features

- 🔑 **User Registration & Login** (Forms Authentication; passwords hashed with SHA-256)  
- 📝 **Expense Management** – Add, Edit, Delete expenses with:
  - Date  
  - Category  
  - Amount  
  - Description  
- 🔍 **Filtering** – By **date range** and **category**  
- 📊 **Summaries**
  - Totals by **Category** (with date filters)  
  - Totals by **Month**  
- 📱 **Responsive UI** via **Bootstrap 5**  
- ⚡ **Pure ADO.NET** (no ORM like EF)  
- 🗄️ **SQL scripts included** under `/Database`  
- 📂 **Clean project structure** (`App_Code`, `App_Data`, `Database`, etc.)  

---

## 🛠 Tech Stack

- **ASP.NET Web Forms** (.NET Framework **4.7.2**)  
- **SQL Server LocalDB** (`(LocalDB)\MSSQLLocalDB`)  
- **ADO.NET** (`SqlConnection`, `SqlCommand`, `SqlDataReader`)  
- **Bootstrap 5** (via CDN)  

---

## 🚀 Quick Start (Local Setup)

1. **Create DB & Tables**
   - Open **SQL Server Management Studio (SSMS)** or `sqlcmd` against LocalDB.
   - Run scripts in order:
     1. `Database/01_create_db.sql`  
     2. `Database/02_create_tables.sql`  
     3. `Database/03_seed_data.sql` → creates user `demo / demo123` with sample expenses  

2. **Configure Connection String**
   - `Web.config` → connection string `ExpenseDb` (default points to `ExpenseTrackerDb`)  
   - Update if your SQL instance or DB name differs.  

3. **Run the App**
   - Open `ExpenseTrackerWebFormsAdo.sln` in **Visual Studio 2019/2022**  
   - Press **F5** (IIS Express)  
   - Login page: `/Auth/Login.aspx`  

4. **Login**
   - Username: `demo`  
   - Password: `demo123`  
   - Or register a new account.  

---

## 📂 Project Structure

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

---

## ⚠️ Notes

- 🔐 **Security**: Demo-only. For production:
  - Enforce strong passwords  
  - Use HTTPS  
  - Add CSRF protection  
  - Harden input validation  
- 🏷 **Categories**: Currently free-text. Can be normalized to a table if desired.  
- 🎨 **Bootstrap**: Uses CDN (local placeholders included under `/Content` and `/Scripts`).  

---

## 📘 ADO.NET Highlights

- Uses **`SqlConnection`**, **`SqlCommand`**, **`SqlDataReader`**  
- Parameterized queries → prevents **SQL Injection**  
- **No Entity Framework / ORM**  

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
