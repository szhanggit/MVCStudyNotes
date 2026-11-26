using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCDemo.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        //public string Index(string id)
        //{
        //    return "The value of Id = " + id;
        //}

        //public string Index(string id, string name)
        //{
        //    return "The value of Id = " + id + " and Name = " + name;
        //}

        public string Index(string id, string name)
        {
            return "The value of Id = " + id + " and Name = " + Request.QueryString["name"];
        }
    }
}