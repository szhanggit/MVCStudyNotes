using ex.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;

namespace ex.Controllers
{
    public class HomeController : Controller
    {
        private Stopwatch timer;

        //[ProfileAction]
        //[ProfileResult]
        //[ProfileAll]
        public string FilterTest()
        {
            return "This is the FilterTest action";
        }

        //protected override void OnActionExecuting(ActionExecutingContext filterContext)
        //{
        //    timer = Stopwatch.StartNew();
        //}
        //protected override void OnResultExecuted(ResultExecutedContext filterContext)
        //{
        //    timer.Stop();
        //    filterContext.HttpContext.Response.Write(
        //    string.Format("<div>Total elapsed time: {0}</div>",
        //    timer.Elapsed.TotalSeconds));
        //}

        public string Index()
        {
            return "This is the Index action on the Home controller";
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