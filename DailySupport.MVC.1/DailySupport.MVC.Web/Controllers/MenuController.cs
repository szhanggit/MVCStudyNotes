using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Web.Infrastructure;
using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DailySupport.MVC.Web.Controllers
{
    [RoutePrefix("Menu")]
    public class MenuController : BaseController
    {
        private IVerticalMenuView verticalMenuView;
        private IMenu menu;
        private ITopMenuDataView topMenuDataView;

        public MenuController(
            IVerticalMenuView verticalMenuView,
            IMenu menu,
            ITopMenuDataView topMenuDataView)
        {
            this.verticalMenuView = verticalMenuView;
            this.menu = menu;
            this.topMenuDataView = topMenuDataView;
        }

        // GET: Menu
        public ActionResult Index()
        {
            return View();
        }

        [ChildActionOnly]
        [Route("TopMenu/{selectedBUId:int}/{selectedMenuId:int}")]
        public ActionResult TopMenu(int? selectedBUId, int? selectedMenuId)
        {
            if (selectedBUId.HasValue)
            {
                topMenuDataView.SelectedBusinessUnitId = selectedBUId.Value;
                topMenuDataView.BusinessUnitList = ConfigService.Instance.BusinessUnitList;
            }

            return View("~/Views/Shared/_TopRadioListMenu.cshtml", topMenuDataView);
        }

        [ChildActionOnly]
        [Route("LeftVerticalMenu/{selectedBUId:int}/{selectedMenuId:int}")]
        public ActionResult LeftVerticalMenu(int? selectedBUId, int? selectedMenuId)
        {
            verticalMenuView.LeftMenuList = menu.GetMenuItems();
            verticalMenuView.SelectedBUId = selectedBUId ?? 0;
            verticalMenuView.SelectedMenuId = selectedMenuId ?? 0;

            return View("~/Views/Shared/_LeftVerticalMenu.cshtml", verticalMenuView);
        }
    }
}