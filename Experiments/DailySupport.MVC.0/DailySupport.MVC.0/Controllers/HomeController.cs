using DailySupport.MVC._0.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DailySupport.MVC._0.Controllers
{
    public class HomeController : Controller
    {
        LogMessage _logMessage = null;

        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";
            _logMessage = new LogMessage();
            var list = _logMessage.GetLogMessage();

            return View();
        }
    }
}
