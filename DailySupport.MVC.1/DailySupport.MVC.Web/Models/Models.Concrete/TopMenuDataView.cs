using DailySupport.MVC.Web.Infrastructure;
using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC.Web.Models.Models.Concrete
{
    public class TopMenuDataView : ITopMenuDataView
    {
        public TopMenuDataView()
        {

        }

        public int SelectedBusinessUnitId { get; set; }
        public int SelectedMenuId { get; set; }
        public List<BusinessUnit> BusinessUnitList { get; set; }
    }
}