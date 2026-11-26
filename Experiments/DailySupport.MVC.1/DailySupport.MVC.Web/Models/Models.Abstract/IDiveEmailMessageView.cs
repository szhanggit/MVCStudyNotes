using DailySupport.MVC.Web.Models.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface IDiveEmailMessageView
    {
        Nullable<int> TaskId { get; set; }
        Nullable<int> MessageStatus { get; set; }
        Nullable<int> MessageLocalId { get; set; }
        Nullable<System.DateTime> CreatedOn { get; set; }
        Nullable<System.DateTime> SentOn { get; set; }
        string Comment { get; set; }
        List<DiveEmailMessageView> GetDiveEmailMessageData(int selectedBUId);
    }
}
