using DailySupport.MVC.Web.Infrastructure;
using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC.Web.Models.Models.Concrete
{
    public class LogMonitorView : ILogMonitorView
    {
        private List<MoveBatchLogView> _moveBatchLogViewList = null;
        private List<AdoraBatchLogView> _adoraBatchLogViewList = null;
        private List<DiveEmailMessageView> _diveEmailMessageViewList = null;
        private List<DiveSlmsMessageView> _diveSlmsMessageViewList = null;
        public LogMonitorView()
        {
            _moveBatchLogViewList = new List<MoveBatchLogView>();
            _adoraBatchLogViewList = new List<AdoraBatchLogView>();
            _diveEmailMessageViewList = new List<DiveEmailMessageView>();
            _diveSlmsMessageViewList = new List<DiveSlmsMessageView>();
        }

        public int SelectedBusinessUnitId { get; set; }
        public int SelectedMenuId { get; set; }
        public List<string> MoveJobList { get; set; }
        public List<AdoraJob> AdoraJobList { get; set; }
        public List<BusinessUnit> BusinessUnitList { get; set; }
        public List<MoveBatchLogView> moveBatchLogList { get { return _moveBatchLogViewList; } set { _moveBatchLogViewList = value; } }
        public List<AdoraBatchLogView> adoraBatchLogList { get { return _adoraBatchLogViewList; } set { _adoraBatchLogViewList = value; } }
        public List<DiveEmailMessageView> diveEmailMessageList { get { return _diveEmailMessageViewList; } set { _diveEmailMessageViewList = value; } }
        public List<DiveSlmsMessageView> diveSlmsMessageList { get { return _diveSlmsMessageViewList; } set { _diveSlmsMessageViewList = value; } }
    }
}