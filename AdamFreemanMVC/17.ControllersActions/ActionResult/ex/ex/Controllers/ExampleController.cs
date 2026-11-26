using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ex.Controllers
{
    public class ExampleController : Controller
    {
        public ViewResult Index()
        {

            //ViewBag.Message = "Hello";
            //ViewBag.Date = DateTime.Now;

            //return View();

            DateTime date = DateTime.Now;
            return View(date);
        }

        public RedirectToRouteResult Redirect()
        {
            //return Redirect("/Example/Index");
            //return RedirectToRoute(new
            //{
            //    controller = "Example",
            //    action = "Index",
            //    ID = "MyID"
            //});
            return RedirectToAction("Index", "Basic");
        }

        public ActionResult StatusCode()
        {
            return new HttpStatusCodeResult(404, "URL cannot be serviced");
        }
        
    }
}