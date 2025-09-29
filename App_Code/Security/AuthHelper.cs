using System;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;
using ExpenseTrackerWebFormsAdo.Models;

namespace ExpenseTrackerWebFormsAdo.Security
{
    public static class AuthHelper
    {
        public static string ToSha256Hex(string input)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static void SignIn(string username)
        {
            FormsAuthentication.SetAuthCookie(username, true);
        }

        public static void SignOut()
        {
            FormsAuthentication.SignOut();
        }

        public static string CurrentUsername()
        {
            return HttpContext.Current?.User?.Identity?.Name;
        }
    }
}
