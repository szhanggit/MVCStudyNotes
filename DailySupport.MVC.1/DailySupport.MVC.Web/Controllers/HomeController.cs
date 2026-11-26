using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using DailySupport.MVC.Data;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Concrete;
using DailySupport.MVC.Web.Infrastructure;
using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DailySupport.MVC.Web.Controllers
{
    [RoutePrefix("Home")]
    public class HomeController : BaseController
    {
        private ILogMonitor logMonitor;
        private ITopMenuDataView topMenuDataView;
        private IMoveBatchLogRepository moveBatchLogRepository;
        private IAdoraBatchLogRepository adoraBatchLogRepository;
        private ISelectedMoveJobLogView selectedMoveJobLogView;
        private ISelectedAdoraJobLogView selectedAdoraJobLogView;

        public HomeController(
            ILogMonitor logMonitor,
            ITopMenuDataView topMenuDataView,
            IMoveBatchLogRepository moveBatchLogRepository,
            IAdoraBatchLogRepository adoraBatchLogRepository,
            ISelectedMoveJobLogView selectedMoveJobLogView,
            ISelectedAdoraJobLogView selectedAdoraJobLogView)
        {
            this.logMonitor = logMonitor;
            this.topMenuDataView = topMenuDataView;
            this.moveBatchLogRepository = moveBatchLogRepository;
            this.adoraBatchLogRepository = adoraBatchLogRepository;
            this.selectedMoveJobLogView = selectedMoveJobLogView;
            this.selectedAdoraJobLogView = selectedAdoraJobLogView;
        }

        //http://localhost:48656/Home/Index/5/0
        [Route("Index/{selectedBUId:int}/{selectedMenuId:int}")]
        public ActionResult Index(int? selectedBUId, int? selectedMenuId)
        {
            ILogMonitorView mor = logMonitor.GetLogMessage(selectedBUId, selectedMenuId);
            return View(mor);
        }

        [Route("GetTheMoveJobLog/{JobName:alpha}/{SelectedBusinessUnit:int}")]
        public ActionResult GetTheMoveJobLog(string JobName, int SelectedBusinessUnit)
        {
            List<BatchLog> list = selectedMoveJobLogView.GetRecentBatchLogs(JobName, SelectedBusinessUnit);
            
            if (Request.IsAjaxRequest())
            {
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return PartialView(list);
            }
        }

        [Route("GetTheAdoraJobLog/{JobTypeId:int}/{SelectedBusinessUnit:int}")]
        public ActionResult GetTheAdoraJobLog(int JobTypeId, int SelectedBusinessUnit)
        {
            List<Batch> list = selectedAdoraJobLogView.GetRecentBatchLogs(JobTypeId, SelectedBusinessUnit);
            if (Request.IsAjaxRequest())
            {
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return PartialView(list);
            }
        }


        [ChildActionOnly]
        [Route("BatchJobSearchingList/{moveJobList}")]
        public ActionResult BatchJobSearchingList(List<string> moveJobList)
        {
            if (!moveJobList.Contains(ConstantValueService.Select))
            {
                moveJobList.Insert(0, ConstantValueService.Select);
            }            
            SelectList sl = ToMoveJobSelectList(moveJobList);
            return View("~/Views/Home/_moveBatchJobSearchingList.cshtml", sl);
        }

        [ChildActionOnly]
        [Route("AdoraJobSearchingList/{adoraJobList}")]
        public ActionResult AdoraJobSearchingList(List<AdoraJob> adoraJobList)
        {
            var job = new AdoraJob();
            job.JobId = -1; job.JobName = " -- Please Select ---- ";
            adoraJobList.Insert(0, job);
            SelectList sl = ToAdoraJobSelectList(adoraJobList);
            return View("~/Views/Home/_adoraBatchJobSearchingList.cshtml", sl);
        }

        //https://www.c-sharpcorner.com/article/dropdownlist-in-asp-net-mvc/
        [NonAction]
        private SelectList ToMoveJobSelectList(List<string> moveJobList)
        {
            List<SelectListItem> list = new List<SelectListItem>();

            foreach (string item in moveJobList)
            {
                list.Add(new SelectListItem()
                {
                    Text = item,
                    Value = item
                });
            }

            return new SelectList(list, "Value", "Text");
        }

        [NonAction]
        private SelectList ToAdoraJobSelectList(List<AdoraJob> adoraJobList)
        {
            List<SelectListItem> list = new List<SelectListItem>();

            foreach (AdoraJob item in adoraJobList)
            {
                list.Add(new SelectListItem()
                {
                    Text = item.JobName,
                    Value = item.JobId.ToString()
                });
            }

            return new SelectList(list, "Value", "Text");
        }
    }
}