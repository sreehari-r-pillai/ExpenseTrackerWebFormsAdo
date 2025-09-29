<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditExpense.aspx.cs" Inherits="ExpenseTrackerWebFormsAdo.Expenses.EditExpense" %>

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

<h3><asp:Literal runat="server" ID="ltTitle" /></h3>
<form method="post" class="row g-3">
  <div class="col-md-3">
    <label class="form-label">Date</label>
    <input type="date" name="date" class="form-control" value="<%: Request.HttpMethod == "GET" ? ViewState["date"] : Request.Form["date"] %>" required />
  </div>
  <div class="col-md-3">
    <label class="form-label">Category</label>
    <input type="text" name="category" class="form-control" value="<%: Request.HttpMethod == "GET" ? ViewState["category"] : Request.Form["category"] %>" required />
  </div>
  <div class="col-md-3">
    <label class="form-label">Amount</label>
    <input type="number" step="0.01" name="amount" class="form-control" value="<%: Request.HttpMethod == "GET" ? ViewState["amount"] : Request.Form["amount"] %>" required />
  </div>
  <div class="col-md-9">
    <label class="form-label">Description</label>
    <input type="text" name="description" class="form-control" value="<%: Request.HttpMethod == "GET" ? ViewState["description"] : Request.Form["description"] %>" />
  </div>
  <div class="col-12">
    <button type="submit" class="btn btn-primary">Save</button>
    <a class="btn btn-secondary" href="/Expenses/Expenses.aspx">Back</a>
    <asp:Literal runat="server" ID="ltMessage" />
  </div>
</form>

</div>
<footer class="text-center text-muted py-3 border-top mt-4">
  <small>Built with ASP.NET Web Forms + ADO.NET • Bootstrap 5</small>
</footer>
</body>
</html>

