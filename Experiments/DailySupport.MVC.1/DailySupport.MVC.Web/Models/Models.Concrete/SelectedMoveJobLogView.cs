using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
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
    public class SelectedMoveJobLogView : ISelectedMoveJobLogView
    {
        private IMoveBatchLogRepository moveBatchLogRepository;
        private IConnectionStringProvider conProvider;
        private IDatabaseProvider databaseProvider;

        public SelectedMoveJobLogView(
            IMoveBatchLogRepository moveBatchLogRepository,
            IConnectionStringProvider conProvider,
            IDatabaseProvider databaseProvider)
        {
            this.moveBatchLogRepository = moveBatchLogRepository;
            this.conProvider = conProvider;
            this.databaseProvider = databaseProvider;
        }

        public List<BatchLog> GetRecentBatchLogs(string JobName, int selectedBUId)
        {
            databaseProvider.SetDatabaseConnection(moveBatchLogRepository.Context, selectedBUId, ConstantValueService.MOVE);
            List<BatchLog> _slist = moveBatchLogRepository.GetRecentBatchLogs(JobName);
            return _slist;
        }
    }
}