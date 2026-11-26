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
            ViewBag.Controller = "Home";
            ViewBag.Action = "Index";
            return View("ActionName");
        }//http://localhost:59324/Home/Index
        //http://localhost:59324/Public/Home/Index
        //http://localhost:59324/XHome/Index
        //http://localhost:59324/Shop/Index
        //http://localhost:59324/Shop/OldAction

        public ActionResult CustomVariable(int id = 0, string catchall = "")
        {
            ViewBag.Controller = "Home";
            ViewBag.Action = "CustomVariable";
            ViewBag.CustomVariable = id;
            return View();
        }//http://localhost:59324/Home/CustomVariable/11 (only available on Chrome)
         //http://localhost:59324/Home/CustomVariable/11/Delete/ItemList (only available on Chrome)

    }
}