using System;
using ExpenseTrackerWebFormsAdo.Repositories;
using ExpenseTrackerWebFormsAdo.Security;

namespace ExpenseTrackerWebFormsAdo.Auth
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Request.HttpMethod == "POST")
            {
                var repo = new UserRepository();
                var u = Request.Form["username"];
                var p = Request.Form["password"];
                if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
                {
                    ltMessage.Text = "<div class='alert alert-warning mt-3'>Username and Password are required.</div>";
                    return;
                }
                if (repo.Create(u, p))
                {
                    AuthHelper.SignIn(u);
                    Response.Redirect("~/Expenses/Expenses.aspx");
                }
                else
                {
                    ltMessage.Text = "<div class='alert alert-danger mt-3'>Username already exists. Choose another.</div>";
                }
            }
        }
    }
}
