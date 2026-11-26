using ProgressBarEx.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace ProgressBarEx.Controllers
{
    /*
     https://www.c-sharpcorner.com/article/progress-bar-in-asp-net-mvc/
         */
    public class ProgressController : Controller
    {
        // GET: Progress  
        Db1 db = new Db1();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Emp_Display()
        {
            return View(db.getEmployeeList());
        }

        [System.Web.Services.WebMethod]
        public JsonResult GetText()
        {
            Db1 db = new Db1();
            var rec = db.getEmployeeList();
            var serializer = new JavaScriptSerializer()
            {
                MaxJsonLength = 999999999
            };
            // Perform your serialization  
            serializer.Serialize(rec);
            return Json(rec, JsonRequestBehavior.AllowGet);
        }
    }
}