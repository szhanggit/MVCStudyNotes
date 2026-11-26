using MVCDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCDemo.Controllers
{
    public class DepartmentController : Controller
    {
        private EmployeeEntities db = new EmployeeEntities();

        // GET: Department
        public ActionResult Index()
        {
            // Retrieve departments, and build SelectList
            ViewBag.Departments = new SelectList(db.Departments, "Id", "Name");

            return View();
        }
    }
}