using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface ICQSearchingConditionView
    {
        SelectList BusinessModelList { get; set; }
        SelectList BusinessTypeList { get; set; }
        string QuotationNumber { get; set; }
        string ProjectName { get; set; }
        int? SelectedBusinessModelId { get; set; }
        int? SelectedBusinessTypeId { get; set; }
        int SelectedBusinessUnitId { get; set; }
    }
}
