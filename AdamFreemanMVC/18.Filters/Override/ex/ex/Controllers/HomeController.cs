using ex.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ex.Controllers
{
    [SimpleMessage(Message = "A", Order = 1)]
    public class HomeController : Controller
    {
        /*
         The sequence is authentication filters, 
         authorization filters, action filters,
         and then result filters.
             */

        //[CustomOverrideActionFilters]        
        [SimpleMessage(Message = "B", Order = 2)]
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