using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MVCDemo.Models;

namespace MVCDemo.Controllers
{
    public class EmployeeController : Controller
    {
        private EmployeeEntities db = new EmployeeEntities();

        // GET: Employee
        public ActionResult Index()
        {
            var employees = db.Employees.Include(e => e.Department);
            return View(employees.ToList());
            //return View("~/Views/Employee/Index.cshtml", employees.ToList());
            //return View("Index.cshtml", employees.ToList());
        }

        // GET: Employee/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employee employee = db.Employees.Find(id);
            if (employee == null)
            {
                return HttpNotFound();
            }
            return View(employee);
        }

        // GET: Employee/Create
        public ActionResult Create()
        {
            ViewBag.DepartmentId = new SelectList(db.Departments, "Id", "Name");
            return View();
        }

        // POST: Employee/Create
        // 为了防止“过多发布”攻击，请启用要绑定到的特定属性，有关 
        // 详细信息，请参阅 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "EmployeeId,Name,Gender,City,DepartmentId")] Employee employee)
        {
            if (string.IsNullOrEmpty(employee.Name))
            {
                ModelState.AddModelError("Name", "The Name field is required.");
            }

            if (ModelState.IsValid)
            {
                db.Employees.Add(employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.DepartmentId = new SelectList(db.Departments, "Id", "Name", employee.DepartmentId);
            return View(employee);
        }

        //[HttpPost]
        //public ActionResult Create(Employee employee)
        //{
        //    if (string.IsNullOrEmpty(employee.Name))
        //    {
        //        ModelState.AddModelError("Name", "The Name field is required.");
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        db.Employees.AddObject(employee);
        //        db.SaveChanges();
        //        return RedirectToAction("Index");
        //    }

        //    ViewBag.DepartmentId = new SelectList(db.Departments, "Id", "Name", employee.DepartmentId);
        //    return View(employee);
        //}

        // GET: Employee/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employee employee = db.Employees.Find(id);
            if (employee == null)
            {
                return HttpNotFound();
            }
            ViewBag.DepartmentId = new SelectList(db.Departments, "Id", "Name", employee.DepartmentId);
            return View(employee);
        }

        // POST: Employee/Edit/5
        // 为了防止“过多发布”攻击，请启用要绑定到的特定属性，有关 
        // 详细信息，请参阅 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "EmployeeId,Name,Gender,City,DepartmentId")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                db.Entry(employee).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.DepartmentId = new SelectList(db.Departments, "Id", "Name", employee.DepartmentId);
            return View(employee);
        }


        //[HttpPost]
        //public ActionResult Edit([Bind(Exclude = "Name")] Employee employee)
        //{
        //    Employee employeeFromDB = db.Employees.Single(x => x.EmployeeId == employee.EmployeeId);

        //    employeeFromDB.EmployeeId = employee.EmployeeId;
        //    employeeFromDB.Gender = employee.Gender;
        //    employeeFromDB.City = employee.City;
        //    employeeFromDB.DepartmentId = employee.DepartmentId;
        //    employee.Name = employeeFromDB.Name;

        //    if (ModelState.IsValid)
        //    {
        //        db.ObjectStateManager.ChangeObjectState(employeeFromDB, EntityState.Modified);
        //        db.SaveChanges();
        //        return RedirectToAction("Index");
        //    }
        //    ViewBag.DepartmentId = new SelectList(db.Departments, "Id", "Name", employee.DepartmentId);
        //    return View(employee);
        //}

        // GET: Employee/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employee employee = db.Employees.Find(id);
            if (employee == null)
            {
                return HttpNotFound();
            }
            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Employee employee = db.Employees.Find(id);
            db.Employees.Remove(employee);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        public ActionResult EmployeesByDepartment()
        {
            var departmentTotals = db.Employees.Include("Department")
                                        .GroupBy(x => x.Department.Name)
                                        .Select(y => new DepartmentTotals
                                        {
                                            Name = y.Key,
                                            Total = y.Count()
                                        }).ToList();

            //var departmentTotals = db.Employees.Include("Department")
            //                .GroupBy(x => x.Department.Name)
            //                .Select(y => new DepartmentTotals
            //                {
            //                    Name = y.Key,
            //                    Total = y.Count()
            //                }).ToList().OrderBy(y => y.Total);

            //var departmentTotals = db.Employees.Include("Department")
            //                .GroupBy(x => x.Department.Name)
            //                .Select(y => new DepartmentTotals
            //                {
            //                    Name = y.Key,
            //                    Total = y.Count()
            //                }).ToList().OrderByDescending(y => y.Total);

            return View(departmentTotals);
        }
    }
}
