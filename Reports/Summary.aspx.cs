using System;
using System.Linq;
using System.Text;
using ExpenseTrackerWebFormsAdo.Repositories;

namespace ExpenseTrackerWebFormsAdo.Reports
{
    public partial class Summary : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated) { Response.Redirect("~/Auth/Login.aspx"); return; }

            DateTime? from = null, to = null;
            if (DateTime.TryParse(Request["from"], out var f)) from = f;
            if (DateTime.TryParse(Request["to"], out var t)) to = t;

            var userRepo = new UserRepository();
            var user = userRepo.GetByUsername(User.Identity.Name);
            if (user == null) { Response.Redirect("~/Auth/Login.aspx"); return; }

            var repo = new ExpenseRepository();
            var byCat = repo.GetTotalsByCategory(user.Id, from, to);
            var byMonth = repo.GetTotalsByMonth(user.Id);

            // Tables
            var sbCat = new StringBuilder("<table class='table table-sm'><thead><tr><th>Category</th><th class='text-end'>Total</th></tr></thead><tbody>");
            foreach (var t1 in byCat) sbCat.Append($"<tr><td>{t1.Category}</td><td class='text-end'>{t1.Total:N2}</td></tr>");
            sbCat.Append("</tbody></table>");
            ltByCategory.Text = sbCat.ToString();

            var sbMonth = new StringBuilder("<table class='table table-sm'><thead><tr><th>Year-Month</th><th class='text-end'>Total</th></tr></thead><tbody>");
            foreach (var m in byMonth) sbMonth.Append($"<tr><td>{m.Year}-{m.Month:00}</td><td class='text-end'>{m.Total:N2}</td></tr>");
            sbMonth.Append("</tbody></table>");
            ltByMonth.Text = sbMonth.ToString();
        }
    }
}
