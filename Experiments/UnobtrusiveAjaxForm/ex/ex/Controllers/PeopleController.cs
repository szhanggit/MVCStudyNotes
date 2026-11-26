using ex.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ex.Controllers
{
    public class PeopleController : Controller
    {
        private Person[] personData = {
        new Person {FirstName = "Adam", LastName = "Freeman", Role =
        Role.Admin},
        new Person {FirstName = "Jacqui", LastName = "Griffyth", Role
        = Role.User},
        new Person {FirstName = "John", LastName = "Smith", Role =
        Role.User},
        new Person {FirstName = "Anne", LastName = "Jones", Role =
        Role.Guest}
        };

        public ActionResult GetPeople()
        {
            return View();
        }

        [HttpPost]
        public PartialViewResult GetPeopleData(string selectedRole)
        {
            IEnumerable<Person> data = personData;
            if (selectedRole != "All")
            {
                Role selected = (Role)Enum.Parse(typeof(Role), selectedRole);
                data = personData.Where(p => p.Role == selected);
            }

            return PartialView("GetPeopleData", data);
        }
    }
}