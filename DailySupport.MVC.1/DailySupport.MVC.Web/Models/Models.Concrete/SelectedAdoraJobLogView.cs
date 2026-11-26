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
    public class SelectedAdoraJobLogView : ISelectedAdoraJobLogView
    {
        private IAdoraBatchLogRepository adoraBatchLogRepository;
        private IDatabaseProvider databaseProvider;

        public SelectedAdoraJobLogView(
            IAdoraBatchLogRepository adoraBatchLogRepository,
            IDatabaseProvider databaseProvider)
        {
            this.adoraBatchLogRepository = adoraBatchLogRepository;
            this.databaseProvider = databaseProvider;
        }

        public List<Batch> GetRecentBatchLogs(int JobTypeId, int selectedBUId)
        {
            databaseProvider.SetDatabaseConnection(adoraBatchLogRepository.Context, selectedBUId, ConstantValueService.ADORA);
            List<Batch> _slist = adoraBatchLogRepository.GetRecentBatchLogs(JobTypeId);
            return _slist;
        }
    }
}