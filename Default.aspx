<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ExpenseTrackerWebFormsAdo.Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Expense Tracker</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</head>
<body>
<nav class="navbar navbar-expand-lg navbar-dark bg-dark">
  <div class="container-fluid">
    <a class="navbar-brand" href="/Default.aspx">ExpenseTracker</a>
    <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarsExample" aria-controls="navbarsExample" aria-expanded="false" aria-label="Toggle navigation">
      <span class="navbar-toggler-icon"></span>
    </button>
    <div class="collapse navbar-collapse" id="navbarsExample">
      <ul class="navbar-nav me-auto mb-2 mb-lg-0">
        <li class="nav-item"><a class="nav-link" href="/Expenses/Expenses.aspx">Expenses</a></li>
        <li class="nav-item"><a class="nav-link" href="/Reports/Summary.aspx">Summary</a></li>
      </ul>
      <div class="d-flex">
        <span class="navbar-text me-3">Hello, <%: Context.User.Identity.IsAuthenticated ? Context.User.Identity.Name : "Guest" %></span>
        <% if (Context.User.Identity.IsAuthenticated) { %>
            <a class="btn btn-outline-light btn-sm" href="/Auth/Login.aspx?logout=1">Logout</a>
        <% } else { %>
            <a class="btn btn-outline-light btn-sm" href="/Auth/Login.aspx">Login</a>
        <% } %>
      </div>
    </div>
  </div>
</nav>
<div class="container my-4">

<div class="p-5 mb-4 bg-light rounded-3">
  <div class="container-fluid py-5">
    <h1 class="display-6 fw-bold">Welcome to Expense Tracker</h1>
    <p class="col-md-8 fs-5">Track your daily spending, view summaries by category and month, and filter by date range. This sample uses pure ADO.NET with SQL Server LocalDB.</p>
    <a class="btn btn-primary btn-lg" href="/Expenses/Expenses.aspx">Get Started</a>
  </div>
</div>

</div>
<footer class="text-center text-muted py-3 border-top mt-4">
  <small>Built with ASP.NET Web Forms + ADO.NET • Bootstrap 5</small>
</footer>
</body>
</html>

