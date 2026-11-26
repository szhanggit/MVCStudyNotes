using MVCDemo.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace MVCDemo.Controllers
{
    public class HomeController : Controller
    {
        private EmployeeEntities db = new EmployeeEntities();

        public ActionResult Index()
        {
            List<Employee> employeeList = new List<Employee>();
            foreach (Employee item in db.Employees.ToList())
            {
                if (item.Photo != null)
                {
                    employeeList.Add(item);
                }
            }

            return View(employeeList);
        }

        public ActionResult Index2()
        {
            List<Employee> employeeList = new List<Employee>();
            foreach (Employee item in db.Employees.ToList())
            {
                if (item.Photo != null)
                {
                    employeeList.Add(item);
                }
            }

            return View(employeeList);
        }

        public ActionResult Details(int id)
        {
            Employee employee = db.Employees.Single(x => x.Id == id);
            return View(employee);
        }

        public ActionResult Edit(int id)
        {
            Employee employee = db.Employees.Single(x => x.Id == id);
            return View(employee);
        }

        [HttpPost]
        public ActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                Employee employeeFromDB = db.Employees.Single(x => x.Id == employee.Id);

                // Populate all the properties except EmailAddrees
                employeeFromDB.FullName = employee.FullName;
                employeeFromDB.Gender = employee.Gender;
                employeeFromDB.Age = employee.Age;
                employeeFromDB.HireDate = employee.HireDate;
                employeeFromDB.Salary = employee.Salary;
                employeeFromDB.PersonalWebSite = employee.PersonalWebSite;

                //db.ObjectStateManager.ChangeObjectState(employeeFromDB, System.Data.EntityState.Modified);
                db.Entry(employee).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Details", new { id = employee.Id });
            }
            return View(employee);
        }
    }
}