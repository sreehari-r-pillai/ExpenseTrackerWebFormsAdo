using System;
using System.Globalization;
using System.Linq;
using System.Text;
using ExpenseTrackerWebFormsAdo.Repositories;
using ExpenseTrackerWebFormsAdo.Security;

namespace ExpenseTrackerWebFormsAdo.Expenses
{
    public partial class Index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Auth/Login.aspx");
                return;
            }

            var repo = new ExpenseRepository();
            DateTime? from = null, to = null;
            if (DateTime.TryParse(Request["from"], out var f)) from = f;
            if (DateTime.TryParse(Request["to"], out var t)) to = t;
            var category = string.IsNullOrWhiteSpace(Request["category"]) ? null : Request["category"];

            // Resolve user id via repository
            var userRepo = new UserRepository();
            var user = userRepo.GetByUsername(User.Identity.Name);
            if (user == null) { Response.Redirect("~/Auth/Login.aspx"); return; }

            var items = repo.GetAll(user.Id, from, to, category);

            var sb = new StringBuilder();
            sb.Append("<div class='table-responsive'><table class='table table-striped align-middle'>");
            sb.Append("<thead><tr><th>Date</th><th>Category</th><th class='text-end'>Amount</th><th>Description</th><th></th></tr></thead><tbody>");
            foreach (var e1 in items)
            {
                sb.Append("<tr>");
                sb.Append($"<td>{e1.Date:yyyy-MM-dd}</td>");
                sb.Append($"<td>{System.Web.HttpUtility.HtmlEncode(e1.Category)}</td>");
                sb.Append($"<td class='text-end'>{e1.Amount:N2}</td>");
                sb.Append($"<td>{System.Web.HttpUtility.HtmlEncode(e1.Description)}</td>");
                sb.Append($"<td class='text-end'>");
                sb.Append($"<a class='btn btn-sm btn-outline-secondary me-1' href='/Expenses/EditExpense.aspx?id={e1.Id}'>Edit</a>");
                sb.Append($"<a class='btn btn-sm btn-outline-danger' href='/Expenses/EditExpense.aspx?delete=1&id={e1.Id}' onclick="return confirm('Delete this expense?');">Delete</a>");
                sb.Append("</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table></div>");
            ltTable.Text = sb.ToString();
        }
    }
}
