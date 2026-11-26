using LoginApp0.Extension;
using LoginApp0.Infrastructure;
using LoginApp0.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LoginApp0.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        [Permission(Role.VoucherRedeem)]
        //[Permission("1,2,3,4")]
        public ActionResult Index()
        {
            bool isMobile = System.Web.HttpContext.Current.Request.Browser.IsMobileDevice;
            bool isAuth = System.Web.HttpContext.Current.User.Identity.IsAuthenticated;
            string Lang = System.Web.HttpContext.Current.User.Identity.GetClaimByName("Lang");
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}