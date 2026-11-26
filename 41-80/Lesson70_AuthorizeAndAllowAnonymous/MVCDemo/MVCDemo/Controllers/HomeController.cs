using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCDemo.Models;

namespace MVCDemo.Controllers
{
    public class HomeController : Controller
    {
        private EmployeeEntities db = new EmployeeEntities();

        [Authorize]
        public ActionResult NonSecureMethod()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult SecureMethod()
        {
            return View();
        }

        public ActionResult Index()
        {
            return View(db.Employees.ToList());
        }

        [HttpPost]
        public ActionResult Delete(IEnumerable<int> employeeIdsToDelete)
        {
            //db.Employees.Where(x => employeeIdsToDelete.Contains(x.ID)).ToList().ForEach(db.Employees.DeleteObject);
            foreach (Employee employee in db.Employees.Where(x => employeeIdsToDelete.Contains(x.ID)).ToList())
            {
                db.Employees.Remove(employee);
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}