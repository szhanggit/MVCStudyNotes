using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using DailySupport.MVC.Data;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Concrete;
using DailySupport.MVC.Web.Infrastructure;
using DailySupport.MVC.Web.Models.Models.Abstract;
using DailySupport.MVC.Web.Models.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DailySupport.MVC.Web.Controllers
{
    [RoutePrefix("CQProjectCode")]
    public class CQProjectCodeController : BaseController
    {
        private ICQProjectCodeView cQProjectCodeView;
        private ICQSearchingConditionView cQSearchingConditionView;
        private ISearchedCQManager searchedCQManager;
        private List<ClientQuotation> _cqList;

        public CQProjectCodeController(
            ICQProjectCodeView cQProjectCodeView,
            ICQSearchingConditionView cQSearchingConditionView,
            ISearchedCQManager searchedCQManager)
        {
            this.cQProjectCodeView = cQProjectCodeView;
            this.cQSearchingConditionView = cQSearchingConditionView;
            this.searchedCQManager = searchedCQManager;
            _cqList = new List<ClientQuotation>();
        }

        // GET: CQProjectCode
        [Route("Index/{selectedBUId:int}/{selectedMenuId:int}")]
        public ActionResult Index(int? selectedBUId, int? selectedMenuId, int? updateStatus)
        {
            cQProjectCodeView.SelectedBusinessUnitId = selectedBUId?? 0;
            cQProjectCodeView.SelectedMenuId = selectedMenuId?? 0;
            cQProjectCodeView.UpdateStatus = updateStatus ?? 0;
            cQProjectCodeView.InitData(selectedBUId??0);
            return View(cQProjectCodeView);
        }

        [ChildActionOnly]
        [Route("SearchClientQuotation/{cqProjectCodeView}")]
        public ActionResult SearchClientQuotation(ICQProjectCodeView cqProjectCodeView)
        {
            cQSearchingConditionView.BusinessModelList = cqProjectCodeView.BusinessModelList;
            cQSearchingConditionView.BusinessTypeList = cqProjectCodeView.BusinessTypeList;
            cQSearchingConditionView.SelectedBusinessUnitId = cqProjectCodeView.SelectedBusinessUnitId;
            return View("~/Views/CQProjectCode/_clientQuotationSearch.cshtml", cQSearchingConditionView);
        }

        //http://localhost:48656/CQProjectCode/ListClientQuotation
        [HttpPost]
        [Route("FindClientQuotation")]
        public ActionResult FindClientQuotation(CQSearchingConditionView SearchCondition)
        {
            _cqList = searchedCQManager.GetSearchResult(SearchCondition);
            cQProjectCodeView.CQList = _cqList;
            cQProjectCodeView.SelectedBusinessUnitId = SearchCondition.SelectedBusinessUnitId;
            cQProjectCodeView.SelectedMenuId = 1;
            cQProjectCodeView.UpdateStatus = 0;
            cQProjectCodeView.InitData(SearchCondition.SelectedBusinessUnitId);
            return View("~/Views/CQProjectCode/index.cshtml", cQProjectCodeView);
        }

        [Route("ListClientQuotation")]
        public ActionResult ListClientQuotation(CQSearchingConditionView cqProjectCodeView)
        {
            return View("~/Views/CQProjectCode/_clientQuotationList.cshtml", cQProjectCodeView);
        }

        [HttpPost]
        [Route("UpdateClientQuotation")]
        public ActionResult UpdateClientQuotation(IEnumerable<ClientQuotation> cqList)
        {
            if (cqList.Count() > 0)
            {
                List<string> _cqNumberList = new List<string>();
                _cqNumberList = cqList.Select(item => item.QuotationNumber).ToList();
                int selectedBUId = cqList.First().SelectedBusinessUnitId;
                int selectedMenuId = cqList.First().SelectedMenuId;

                bool resultFlag = searchedCQManager.UpdateCQList(_cqNumberList, cqList, selectedBUId);

                cQProjectCodeView.SelectedBusinessUnitId = selectedBUId;
                cQProjectCodeView.SelectedMenuId = selectedMenuId;
                cQProjectCodeView.UpdateStatus = resultFlag? 1:2;
                cQProjectCodeView.InitData(selectedBUId);

                return View("~/Views/CQProjectCode/index.cshtml", cQProjectCodeView);
            }
            else
            {
                return View("~/Views/CQProjectCode/index.cshtml");
            }
        }
    }
}