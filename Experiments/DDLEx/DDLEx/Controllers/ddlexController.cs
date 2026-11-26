using DDLEx.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DDLEx.Controllers
{
    public class ddlexController : Controller
    {
        // GET: ddlex
        public ActionResult Index()
        {
            RedeemReportViewModel rrvm = new RedeemReportViewModel();
            return View(rrvm);
        }
    }
}