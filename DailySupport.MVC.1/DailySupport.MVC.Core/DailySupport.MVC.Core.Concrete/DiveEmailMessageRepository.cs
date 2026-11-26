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
    public class DiveEmailMessageRepository : DiveDBRepository, IDiveEmailMessageRepository
    {
        private List<spFetchDiveEmailData_Result> _list = null;

        public DiveEmailMessageRepository(IDiveDbContext context) : base(context)
        {
            _list = new List<spFetchDiveEmailData_Result>();
        }

        public List<spFetchDiveEmailData_Result> GetCheckedDiveEmailMessageLogData()
        {
            _list = ((GR_EV_UAT_DIVEEntities)context).spFetchDiveEmailData().ToList();
            return _list;
        }
    }
}
