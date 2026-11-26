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
    public class AdoraBatchLogView : IAdoraBatchLogView
    {
        private IAdoraBatchLogRepository adoraBatchLogRepository;
        private IConnectionStringProvider conProvider;
        private IListTypeConvertingHelper listTypeConvertingHelper;
        private List<spAdoraCheckingData_Result> _splist;
        private List<AdoraBatchLogView> _list;
        private IDatabaseProvider databaseProvider;

        public AdoraBatchLogView()
        {

        }

        public AdoraBatchLogView(
            IAdoraBatchLogRepository adoraBatchLogRepository,
            IConnectionStringProvider conProvider,
            IListTypeConvertingHelper listTypeConvertingHelper,
            IDatabaseProvider databaseProvider)
        {
            this.adoraBatchLogRepository = adoraBatchLogRepository;
            this.conProvider = conProvider;
            this.listTypeConvertingHelper = listTypeConvertingHelper;
            this.databaseProvider = databaseProvider;
            _splist = new List<spAdoraCheckingData_Result>();
            _list = new List<AdoraBatchLogView>();
        }

        public string BatchName { get; set; }
        public Nullable<System.DateTime> ExecuteStartTime { get; set; }
        public Nullable<decimal> ExecutePeriod { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<int> Diff { get; set; }

        public List<AdoraBatchLogView> GetAdoraBatchLogData(int selectedBUId)
        {
            databaseProvider.SetDatabaseConnection(adoraBatchLogRepository.Context, selectedBUId, ConstantValueService.ADORA);
            _splist = adoraBatchLogRepository.GetCheckedAdoraBatchLogData();
            listTypeConvertingHelper.ConvertList<spAdoraCheckingData_Result, AdoraBatchLogView>(_splist, _list);
            return _list;
        }
    }
}