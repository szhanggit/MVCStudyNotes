using MVCDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace MVCDemo.Controllers
{
    public class HomeController : Controller
    {
        private EmployeeEntities db = new EmployeeEntities();

        public ActionResult Details(int id)
        {
            List<Employee> employeeList = new List<Employee>();
            Employee employee = db.Employees.Single(x => x.Id == id);
            employeeList.Add(employee);
            employee.Gender = null;
            return View(employee);
        }
    }
}