using LoginApp0.Models;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace LoginApp0.Controllers
{
    //[Authorize]
    public class AccountController : Controller
    {
        // GET: Account
        //[AllowAnonymous]
        public ActionResult Index()
        {
            return View();
        }

        //[AllowAnonymous]
        public ActionResult Login()
        {
            return View("Index");
        }

        [HttpPost]
        //[AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModelRequest model)
        {
            List<UserFeature> featureList = new List<UserFeature> {
                new UserFeature{ Id = 1, RoleName = "VoucherRedeem" },
                new UserFeature{ Id = 2, RoleName = "VoucherReverseRedeem" },
                new UserFeature{ Id = 3, RoleName = "VoucherQuery" },
                new UserFeature{ Id = 4, RoleName = "IssuedReport" },
                new UserFeature{ Id = 5, RoleName = "CirculateReport" },
                new UserFeature{ Id = 6, RoleName = "RedeemReport" },
                new UserFeature{ Id = 7, RoleName = "ValidationPassword" },
            };
            string featureListStr = JsonConvert.SerializeObject(featureList);

            var claimsIdentity = new ClaimsIdentity(new List<Claim>() {
                            new Claim("Account", model.AccountName),
                            new Claim("AccountPwd", model.AccountPwd),
                            new Claim("UserFeatureList", featureListStr),
                        }, DefaultAuthenticationTypes.ApplicationCookie);
            claimsIdentity.AddClaim(new Claim("Lang", "en"));

            AuthenticationProperties options = new AuthenticationProperties
            {
                IssuedUtc = DateTime.UtcNow,
                ExpiresUtc = DateTime.UtcNow.AddHours(12),
                IsPersistent = false
            };

            AuthManager.SignOut();
            AuthManager.SignIn(options, claimsIdentity);
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Logout()
        {
            if (System.Web.HttpContext.Current.User.Identity.IsAuthenticated)
            {
                AuthManager.SignOut();
            }
            return View();
        }

        private IAuthenticationManager AuthManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }
    }
}