using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ex.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View("ActionName");
            //return View();
        }

        public ActionResult CustomVariable(string id = "DefaultId")
        {
            ViewBag.Controller = "Home";
            ViewBag.Action = "CustomVariable";
            ViewBag.CustomVariable = id;
            return View();
        }

        public ViewResult MyActionMethod()
        {
            string myActionUrl = Url.Action("Index", new { id = "MyID" });
            string myRouteUrl = Url.RouteUrl(new
            {
                controller = "Home",
                action = "Index"
            });
            //... do something with URLs...
            return View();
        }

        public ActionResult MyRedirectMethod()
        {
            //return RedirectToAction("CustomVariable", "Home", new { id = "MyID" });
            return RedirectToRoute(new
            {
                controller = "Home",
                action = "CustomVariable",
                id = "MyID"
            });
        }//http://localhost:57068/Home/MyRedirectMethod
    }
}