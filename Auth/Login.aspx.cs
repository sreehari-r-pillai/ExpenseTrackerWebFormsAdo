using System;
using ExpenseTrackerWebFormsAdo.Repositories;
using ExpenseTrackerWebFormsAdo.Security;

namespace ExpenseTrackerWebFormsAdo.Auth
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["logout"] == "1")
            {
                AuthHelper.SignOut();
                Response.Redirect("~/Auth/Login.aspx");
                return;
            }
            if (IsPostBack) return;

            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Expenses/Expenses.aspx");
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Request.HttpMethod == "POST")
            {
                var repo = new UserRepository();
                var u = Request.Form["username"];
                var p = Request.Form["password"];
                if (repo.ValidateCredentials(u, p))
                {
                    AuthHelper.SignIn(u);
                    Response.Redirect("~/Expenses/Expenses.aspx");
                }
                else
                {
                    ltMessage.Text = "<div class='alert alert-danger mt-3'>Invalid username or password.</div>";
                }
            }
        }
    }
}
