using e = DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface ICQProjectCodeView
    {
        int SelectedBusinessUnitId { get; set; }
        int SelectedMenuId { get; set; }
        int UpdateStatus { get; set; }
        SelectList BusinessModelList { get; set; }
        SelectList BusinessTypeList { get; set; }
        void InitData(int selectedBUId);
        IEnumerable<ClientQuotation> CQList { get; set; }
    }
}
