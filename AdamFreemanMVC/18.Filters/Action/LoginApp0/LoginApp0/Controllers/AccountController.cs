using LoginApp0.Infrastructure;
using LoginApp0.Models;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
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

        [DoesNotRequireSSL]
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
            var claimsIdentity = new ClaimsIdentity(new List<Claim>() {
                            new Claim("Account", model.AccountName),
                            new Claim("AccountPwd", model.AccountPwd),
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

        private IAuthenticationManager AuthManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }
    }
}