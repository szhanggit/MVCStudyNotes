using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC._0.Models
{
    public class LogMessage
    {
        private MoveBatchLog _moveBatchLog = null;
        private AdoraBatchLog _adoraBatchLog = null;
        private DiveEmailMessage _diveEmailMessage = null;
        private DiveSlmsMessage _diveSlmsMessage = null;
        private List<MoveBatchLog> _moveBatchLogList = null;
        private List<AdoraBatchLog> _adoraBatchLogList = null;
        private List<DiveEmailMessage> _diveEmailMessageList = null;
        private List<DiveSlmsMessage> _diveSlmsMessageList = null;

        public LogMessage()
        {
            _moveBatchLog = new MoveBatchLog();
            _adoraBatchLog = new AdoraBatchLog();
            _diveEmailMessage = new DiveEmailMessage();
            _diveSlmsMessage = new DiveSlmsMessage();
            _moveBatchLogList = new List<MoveBatchLog>();
            _adoraBatchLogList = new List<AdoraBatchLog>();
            _diveEmailMessageList = new List<DiveEmailMessage>();
            _diveSlmsMessageList = new List<DiveSlmsMessage>();
        }

        public List<MoveBatchLog> moveBatchLogList { get { return _moveBatchLogList; } }
        public List<AdoraBatchLog> adoraBatchLogList { get { return _adoraBatchLogList; } }
        public List<DiveEmailMessage> diveEmailMessageList { get { return _diveEmailMessageList; } }
        public List<DiveSlmsMessage> diveSlmsMessageList { get { return _diveSlmsMessageList; } }

        public LogMessage GetLogMessage()
        {
            LogMessage _logMessage = new LogMessage();
            _logMessage._moveBatchLogList = _moveBatchLog.GetMoveBatchLogData();
            _logMessage._adoraBatchLogList = _adoraBatchLog.GetAdoraBatchLogData();
            _logMessage._diveEmailMessageList = _diveEmailMessage.GetDiveEmailMessage();
            _logMessage._diveSlmsMessageList = _diveSlmsMessage.GetDiveSlmsMessage();
            return _logMessage;
        }
    }
}