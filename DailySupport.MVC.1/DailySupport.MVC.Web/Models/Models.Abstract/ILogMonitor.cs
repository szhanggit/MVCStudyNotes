using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface ILogMonitor
    {
        ILogMonitorView GetLogMessage(int? selectedBUId, int? selectedMenuId);
    }
}
