using DailySupport.MVC.Common;
using DailySupport.MVC.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC._0.Models
{
    public class MoveBatchLog
    {
        List<MoveBatchLog> _list = null;
        MoveData _md = null;

        public MoveBatchLog()
        {
            _list = new List<MoveBatchLog>();
            _md = new MoveData();
        }

        public string BatchName { get; set; }
        public Nullable<System.DateTime> ExecuteStartTime { get; set; }
        public Nullable<decimal> ExecutePeriod { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<int> Diff { get; set; }

        public List<MoveBatchLog> GetMoveBatchLogData()
        {
            _md.GetMoveBatchLogData().ConvertList<spMoveCheckingData_Result, MoveBatchLog>(_list);
            return _list;
        }
    }
}