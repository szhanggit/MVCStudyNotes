using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCDemo.Models
{
    public class Company
    {
        private EmployeeEntities db = new EmployeeEntities();
        public string SelectedDepartment { get; set; }
        public List<Department> Departments
        {
            get
            {
                return db.Departments.ToList();
            }
        }
    }
}