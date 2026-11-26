using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCDemo.Models
{
    public class Company
    {
        private EmployeeEntities db = new EmployeeEntities();
        public Employee CompanyDirector
        {
            get
            {
                return db.Employees.Single(x => x.Id == 1);
            }
        }
    }
}