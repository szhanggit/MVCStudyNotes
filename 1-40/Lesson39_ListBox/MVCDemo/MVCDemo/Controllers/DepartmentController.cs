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
        /*public ActionResult Index()
        {
            // Retrieve departments, and build SelectList
            //ViewBag.Departments = new SelectList(db.Departments, "Id", "Name");
            ViewBag.Departments = new SelectList(db.Departments, "Id", "Name", "1");

            return View();
        }*/

        public ActionResult Index()
        {
            List<SelectListItem> selectListItems = new List<SelectListItem>();

            foreach (Department department in db.Departments)
            {
                SelectListItem selectListItem = new SelectListItem
                {
                    Text = department.Name,
                    Value = department.Id.ToString(),
                    Selected = department.IsSelected.HasValue ? department.IsSelected.Value : false
                };
                selectListItems.Add(selectListItem);
            }

            ViewBag.Departments = selectListItems;
            return View();
        }
    }
}