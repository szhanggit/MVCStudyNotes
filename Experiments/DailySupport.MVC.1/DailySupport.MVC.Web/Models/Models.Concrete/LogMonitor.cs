using DailySupport.MVC.Data;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using DailySupport.MVC.Web.Infrastructure;
using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC.Web.Models.Models.Concrete
{
    public class LogMonitor : ILogMonitor
    {
        private ILogMonitorView logMonitorView;
        private IMoveBatchLogView moveBatchLogView;
        private IAdoraBatchLogView adoraBatchLogView;
        private IDiveEmailMessageView diveEmailMessageView;
        private IDiveSlmsMessageView diveSlmsMessageView;
        private IConvertBasicTypeHelper convertBasicTypeHelper;
        private IDatabaseProvider databaseProvider;

        public LogMonitor(
            ILogMonitorView logMonitorView,
            IMoveBatchLogView moveBatchLogView,
            IAdoraBatchLogView adoraBatchLogView,
            IDiveEmailMessageView diveEmailMessageView,
            IDiveSlmsMessageView diveSlmsMessageView,
            IConvertBasicTypeHelper convertBasicTypeHelper,
            IDatabaseProvider databaseProvider)
        {
            this.logMonitorView = logMonitorView;
            this.moveBatchLogView = moveBatchLogView;
            this.adoraBatchLogView = adoraBatchLogView;
            this.diveEmailMessageView = diveEmailMessageView;
            this.diveSlmsMessageView = diveSlmsMessageView;
            this.convertBasicTypeHelper = convertBasicTypeHelper;
            this.databaseProvider = databaseProvider;
        }

        public ILogMonitorView GetLogMessage(int? selectedBUId, int? selectedMenuId)
        {
            logMonitorView.SelectedMenuId = selectedMenuId??0;
            int? defaultBusinessUnitId = convertBasicTypeHelper
                .ConvertStrToInt(ConfigService.Instance.ApSetting[ConstantValueService.DefaultBusinessUnit]);
            if (defaultBusinessUnitId.HasValue && !selectedBUId.HasValue)
            {
                logMonitorView.SelectedBusinessUnitId = defaultBusinessUnitId.Value;
                selectedBUId = defaultBusinessUnitId.Value;
            }
            else
            {
                logMonitorView.SelectedBusinessUnitId = selectedBUId.Value;
            }

            logMonitorView.MoveJobList = ConfigService.Instance.MoveJobList;
            logMonitorView.AdoraJobList = ConfigService.Instance.AdoraJobList;
            logMonitorView.BusinessUnitList = ConfigService.Instance.BusinessUnitList;

            logMonitorView.moveBatchLogList = moveBatchLogView.GetMoveBatchLogData(selectedBUId??0);
            logMonitorView.adoraBatchLogList = adoraBatchLogView.GetAdoraBatchLogData(selectedBUId??0);
            logMonitorView.diveEmailMessageList = diveEmailMessageView.GetDiveEmailMessageData(selectedBUId??0);
            logMonitorView.diveSlmsMessageList = diveSlmsMessageView.GetDiveSlmsMessageData(selectedBUId??0);

            return logMonitorView;
        }
    }
}