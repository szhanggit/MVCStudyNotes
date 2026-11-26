using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete
{
    public class AdoraBatchLogRepository : AdoraDBRepository, IAdoraBatchLogRepository
    {
        private List<spAdoraCheckingData_Result> _list = null;

        public AdoraBatchLogRepository(IAdoraDbContext context) : base(context)
        {
            _list = new List<spAdoraCheckingData_Result>();
        }

        public List<spAdoraCheckingData_Result> GetCheckedAdoraBatchLogData()
        {
            _list = ((GR_EV_UAT_ADORAEntities)context).spAdoraCheckingData().ToList();
            return _list;
        }

        public List<Batch> GetRecentBatchLogs(int JobTypeId)
        {
            List<Batch> _list = new List<Batch>();
            //var list = (from u in this.GetAll<BatchLog>() orderby u.Id descending select u).Take<BatchLog>(100).ToList();
            _list = this.GetAll<Batch>().Where(item => item.BatchType == JobTypeId).OrderByDescending(i => i.Id).Take<Batch>(20).ToList();
            return _list;
        }
    }
}
