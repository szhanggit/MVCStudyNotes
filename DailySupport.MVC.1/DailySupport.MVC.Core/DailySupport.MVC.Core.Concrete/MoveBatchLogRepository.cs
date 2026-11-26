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
    public class MoveBatchLogRepository : MoveDBRepository, IMoveBatchLogRepository
    {
        private List<spMoveCheckingData_Result> _list = null;

        public MoveBatchLogRepository(IMoveDbContext context) : base(context)
        {
            _list = new List<spMoveCheckingData_Result>();
        }

        public List<spMoveCheckingData_Result> GetCheckedMoveBatchLogData()
        {
            _list = ((GR_EV_UAT_MOVEEntities)context).spMoveCheckingData().ToList();            
            return _list;
        }

        public List<BatchLog> GetRecentBatchLogs(string JobName)
        {
            List<BatchLog> _list = new List<BatchLog>();
            //var list = (from u in this.GetAll<BatchLog>() orderby u.Id descending select u).Take<BatchLog>(100).ToList();
            _list = this.GetAll<BatchLog>().Where(item => item.BatchName == JobName)
                .OrderByDescending(i => i.Id).Take<BatchLog>(20).ToList();
            return _list;
        }
    }
}
