using DailySupport.MVC.Web.Models.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface IAdoraBatchLogView
    {
        string BatchName { get; set; }
        Nullable<System.DateTime> ExecuteStartTime { get; set; }
        Nullable<decimal> ExecutePeriod { get; set; }
        Nullable<int> Status { get; set; }
        Nullable<int> Diff { get; set; }
        List<AdoraBatchLogView> GetAdoraBatchLogData(int selectedBUId);
    }
}
