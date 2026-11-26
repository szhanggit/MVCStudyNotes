using DailySupport.MVC._0.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DailySupport.MVC._0.Controllers
{
    public class TXDashboardController : Controller
    {
        LogMessage _logMessage = null;

        // GET: TXDashboard
        public ActionResult Index()
        {
            _logMessage = new LogMessage();
            LogMessage LM = _logMessage.GetLogMessage();
            return View(LM);
        }

        // GET: TXDashboard/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TXDashboard/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TXDashboard/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: TXDashboard/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TXDashboard/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: TXDashboard/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TXDashboard/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
