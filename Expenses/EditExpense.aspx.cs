using System;
using ExpenseTrackerWebFormsAdo.Models;
using ExpenseTrackerWebFormsAdo.Repositories;

namespace ExpenseTrackerWebFormsAdo.Expenses
{
    public partial class EditExpense : System.Web.UI.Page
    {
        int _id;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Auth/Login.aspx");
                return;
            }

            int.TryParse(Request["id"], out _id);

            var userRepo = new UserRepository();
            var user = userRepo.GetByUsername(User.Identity.Name);
            if (user == null) { Response.Redirect("~/Auth/Login.aspx"); return; }

            var repo = new ExpenseRepository();

            if (Request["delete"] == "1" && _id > 0)
            {
                if (repo.Delete(_id, user.Id))
                    Response.Redirect("~/Expenses/Expenses.aspx");
                else
                    ltMessage.Text = "<div class='alert alert-danger mt-3'>Delete failed.</div>";
                return;
            }

            if (!IsPostBack)
            {
                if (_id > 0)
                {
                    var exp = repo.GetById(_id, user.Id);
                    ltTitle.Text = "Edit Expense";
                    if (exp != null)
                    {
                        ViewState["date"] = exp.Date.ToString("yyyy-MM-dd");
                        ViewState["category"] = exp.Category;
                        ViewState["amount"] = exp.Amount.ToString("0.00");
                        ViewState["description"] = exp.Description ?? "";
                    }
                }
                else
                {
                    ltTitle.Text = "Add Expense";
                    ViewState["date"] = DateTime.Now.ToString("yyyy-MM-dd");
                }
            }
            else
            {
                // Save
                var exp = new Expense
                {
                    Id = _id,
                    UserId = user.Id,
                    Date = DateTime.Parse(Request.Form["date"]),
                    Category = Request.Form["category"],
                    Amount = decimal.Parse(Request.Form["amount"]),
                    Description = Request.Form["description"]
                };

                bool ok;
                if (_id > 0) ok = repo.Update(exp);
                else { var newId = repo.Create(exp); ok = newId > 0; }

                if (ok) Response.Redirect("~/Expenses/Expenses.aspx");
                else ltMessage.Text = "<div class='alert alert-danger mt-3'>Save failed.</div>";
            }
        }
    }
}
