using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DailySupport.MVC.Web.Models.Models.Concrete
{
    public class CQSearchingConditionView : ICQSearchingConditionView
    {
        public CQSearchingConditionView()
        {

        }

        public SelectList BusinessModelList { get; set; }
        public SelectList BusinessTypeList { get; set; }
        public string QuotationNumber { get; set; }
        public string ProjectName { get; set; }
        public int? SelectedBusinessModelId { get; set; }
        public int? SelectedBusinessTypeId { get; set; }
        public int SelectedBusinessUnitId { get; set; }
    }
}