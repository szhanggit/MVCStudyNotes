using DailySupport.MVC.Web.Infrastructure;
using DailySupport.MVC.Web.Models.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface ILogMonitorView
    {
        int SelectedBusinessUnitId { get; set; }
        int SelectedMenuId { get; set; }
        List<string> MoveJobList { get; set; }
        List<AdoraJob> AdoraJobList { get; set; }
        List<BusinessUnit> BusinessUnitList { get; set; }
        List<MoveBatchLogView> moveBatchLogList { get; set; }
        List<AdoraBatchLogView> adoraBatchLogList { get; set; }
        List<DiveEmailMessageView> diveEmailMessageList { get; set; }
        List<DiveSlmsMessageView> diveSlmsMessageList { get; set; }
    }
}
