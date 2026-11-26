using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract
{
    public interface IMoveBatchLogRepository : IRepository
    {
        List<spMoveCheckingData_Result> GetCheckedMoveBatchLogData();
        GR_EV_UAT_MOVEEntities Context { get; }
        List<BatchLog> GetRecentBatchLogs(string JobName);
    }
}
