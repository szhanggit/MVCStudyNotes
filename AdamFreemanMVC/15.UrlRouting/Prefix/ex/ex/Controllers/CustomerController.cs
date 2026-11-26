using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ex.Controllers
{
    [RoutePrefix("Users")]
    public class CustomerController : Controller
    {
        [Route("~/Test")]
        public ActionResult Index()
        {
            ViewBag.Controller = "Customer";
            ViewBag.Action = "Index";
            return View("ActionName");
        }//http://localhost:59324/Test/ with ~/
        //http://localhost:59324/Users/Test/ without ~/

        [Route("Add/{user}/{id:int}")]
        public string Create(string user, int id)
        {
            return string.Format("Create Method - User: {0}, ID: {1}", user, id);
        }//http://localhost:59324/Users/Add/Adam/100

        [Route("Add/{user}/{password:alpha:length(6)}")]
        public string ChangePass(string user, string password)
        {
            return string.Format("ChangePass Method - User: {0}, Pass: {1}",
                user, password);
        }//http://localhost:59324/Users/Add/admin/secret
    }
}