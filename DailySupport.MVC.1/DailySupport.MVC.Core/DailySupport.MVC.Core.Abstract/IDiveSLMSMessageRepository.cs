using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract
{
    public interface IDiveSLMSMessageRepository : IRepository
    {
        List<spFetchDiveSLMSData_Result> GetCheckedDiveSLMSMessageLogData();
        GR_EV_UAT_DIVEEntities Context { get; }
    }
}
