using DailySupport.MVC.Common;
using DailySupport.MVC.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC._0.Models
{
    public class DiveSlmsMessage
    {
        List<DiveSlmsMessage> _list = null;
        DiveData _diveData = null;

        public DiveSlmsMessage()
        {
            _list = new List<DiveSlmsMessage>();
            _diveData = new DiveData();
        }

        public Nullable<int> TaskId { get; set; }
        public Nullable<int> MessageStatus { get; set; }
        public Nullable<int> MessageLocalId { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> SentOn { get; set; }
        public string Comment { get; set; }

        public List<DiveSlmsMessage> GetDiveSlmsMessage()
        {
            _diveData.GetSLMSMessageData().ConvertList<spFetchDiveSLMSData_Result, DiveSlmsMessage>(_list);
            return _list;
        }
    }
}