using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface ISelectedAdoraJobLogView
    {
        List<Batch> GetRecentBatchLogs(int JobTypeId, int selectedBUId);
    }
}
