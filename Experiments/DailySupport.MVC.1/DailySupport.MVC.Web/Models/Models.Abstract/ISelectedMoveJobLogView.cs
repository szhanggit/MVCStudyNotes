using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface ISelectedMoveJobLogView
    {
        List<BatchLog> GetRecentBatchLogs(string JobName, int selectedBUId);
    }
}
