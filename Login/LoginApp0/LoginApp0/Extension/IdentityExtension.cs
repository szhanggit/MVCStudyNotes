using System.Security.Claims;
using System.Security.Principal;
using System.Web;

namespace LoginApp0.Extension
{
    public static class IdentityExtension
    {
        public static string GetClaimByName(string name)
        {
            return HttpContext.Current.User.Identity.GetClaimByName(name);
        }

        public static string GetClaimByName(this IIdentity user, string name)
        {
            var claim = ((ClaimsIdentity)user).FindFirst(name);
            return claim?.Value;
        }
    }
}