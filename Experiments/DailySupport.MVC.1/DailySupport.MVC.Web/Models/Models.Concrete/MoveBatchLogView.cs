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
    public class MoveBatchLogView : IMoveBatchLogView
    {
        private IMoveBatchLogRepository moveBatchLogRepository;
        private IConnectionStringProvider conProvider;
        private IListTypeConvertingHelper listTypeConvertingHelper;
        private List<spMoveCheckingData_Result> _splist;
        private List<MoveBatchLogView> _list;
        private IDatabaseProvider databaseProvider;

        public MoveBatchLogView()
        {

        }
        public MoveBatchLogView(
            IMoveBatchLogRepository moveBatchLogRepository,
            IConnectionStringProvider conProvider,
            IListTypeConvertingHelper listTypeConvertingHelper,
            IDatabaseProvider databaseProvider)
        {
            this.moveBatchLogRepository = moveBatchLogRepository;
            this.conProvider = conProvider;
            this.listTypeConvertingHelper = listTypeConvertingHelper;
            this.databaseProvider = databaseProvider;
            _splist = new List<spMoveCheckingData_Result>();
            _list = new List<MoveBatchLogView>();
        }

        public string BatchName { get; set; }
        public Nullable<System.DateTime> ExecuteStartTime { get; set; }
        public Nullable<decimal> ExecutePeriod { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<int> Diff { get; set; }

        public List<MoveBatchLogView> GetMoveBatchLogData(int selectedBUId)
        {
            databaseProvider.SetDatabaseConnection(moveBatchLogRepository.Context, selectedBUId, ConstantValueService.MOVE);
            _splist = moveBatchLogRepository.GetCheckedMoveBatchLogData();
            listTypeConvertingHelper.ConvertList<spMoveCheckingData_Result, MoveBatchLogView>(_splist, _list);
            return _list;
        }
    }
}