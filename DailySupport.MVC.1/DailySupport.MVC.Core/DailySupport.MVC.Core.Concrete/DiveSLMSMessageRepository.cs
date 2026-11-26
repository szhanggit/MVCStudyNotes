using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete
{
    public class DiveSLMSMessageRepository : DiveDBRepository, IDiveSLMSMessageRepository
    {
        private List<spFetchDiveSLMSData_Result> _list = null;

        public DiveSLMSMessageRepository(IDiveDbContext context) : base(context)
        {
            _list = new List<spFetchDiveSLMSData_Result>();
        }

        public List<spFetchDiveSLMSData_Result> GetCheckedDiveSLMSMessageLogData()
        {
            _list = ((GR_EV_UAT_DIVEEntities)context).spFetchDiveSLMSData().ToList();
            return _list;
        }
    }
}
