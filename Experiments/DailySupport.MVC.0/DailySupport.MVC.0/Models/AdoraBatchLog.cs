using DailySupport.MVC.Common;
using DailySupport.MVC.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC._0.Models
{
    public class AdoraBatchLog
    {
        List<AdoraBatchLog> _list = null;
        AdoraData _ad = null;

        public AdoraBatchLog()
        {
            _list = new List<AdoraBatchLog>();
            _ad = new AdoraData();
        }

        public string BatchName { get; set; }
        public Nullable<System.DateTime> ExecuteStartTime { get; set; }
        public Nullable<decimal> ExecutePeriod { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<int> Diff { get; set; }

        public List<AdoraBatchLog> GetAdoraBatchLogData()
        {
            _ad.GetAdoraBatchLogData().ConvertList<spAdoraCheckingData_Result, AdoraBatchLog>(_list);
            return _list;
        }
    }
}