using SwitchLan2.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace SwitchLan2.Controllers
{
    [Localization]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            //Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("zh-CN");
            //Thread.CurrentThread.CurrentUICulture = new CultureInfo("zh-CN");
            //string language = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            
            ViewBag.Message = Resources.Global.Home_Index_Message;
            string test = Resources.Phrase.Title;
            string test2 = Res.Lan.Title;
            string title = "Title".ToLocalString();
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