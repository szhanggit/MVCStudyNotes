using DailySupport.MVC.Common;
using DailySupport.MVC.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC._0.Models
{
    public class DiveEmailMessage
    {
        List<DiveEmailMessage> _list = null;
        DiveData _diveData = null;

        public DiveEmailMessage()
        {
            _list = new List<DiveEmailMessage>();
            _diveData = new DiveData();
        }

        public Nullable<int> TaskId { get; set; }
        public Nullable<int> MessageStatus { get; set; }
        public Nullable<int> MessageLocalId { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> SentOn { get; set; }
        public string Comment { get; set; }

        public List<DiveEmailMessage> GetDiveEmailMessage()
        {
            _diveData.GetEmailMessageData().ConvertList<spFetchDiveEmailData_Result, DiveEmailMessage>(_list);
            return _list;
        }
    }
}