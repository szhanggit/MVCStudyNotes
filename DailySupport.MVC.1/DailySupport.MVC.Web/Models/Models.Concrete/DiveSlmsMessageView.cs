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
    public class DiveSlmsMessageView : IDiveSlmsMessageView
    {
        private IDiveSLMSMessageRepository diveSLMSMessageRepository;
        private IConnectionStringProvider conProvider;
        private IListTypeConvertingHelper listTypeConvertingHelper;
        private List<spFetchDiveSLMSData_Result> _splist;
        private List<DiveSlmsMessageView> _list;
        private IDatabaseProvider databaseProvider;

        public DiveSlmsMessageView()
        {

        }

        public DiveSlmsMessageView(
            IDiveSLMSMessageRepository diveSLMSMessageRepository,
            IConnectionStringProvider conProvider,
            IListTypeConvertingHelper listTypeConvertingHelper,
            IDatabaseProvider databaseProvider)
        {
            this.diveSLMSMessageRepository = diveSLMSMessageRepository;
            this.conProvider = conProvider;
            this.listTypeConvertingHelper = listTypeConvertingHelper;
            this.databaseProvider = databaseProvider;
            _splist = new List<spFetchDiveSLMSData_Result>();
            _list = new List<DiveSlmsMessageView>();
        }

        public Nullable<int> TaskId { get; set; }
        public Nullable<int> MessageStatus { get; set; }
        public Nullable<int> MessageLocalId { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> SentOn { get; set; }
        public string Comment { get; set; }

        public List<DiveSlmsMessageView> GetDiveSlmsMessageData(int selectedBUId)
        {
            databaseProvider.SetDatabaseConnection(diveSLMSMessageRepository.Context, selectedBUId, ConstantValueService.DIVE);
            _splist = diveSLMSMessageRepository.GetCheckedDiveSLMSMessageLogData();
            listTypeConvertingHelper.ConvertList<spFetchDiveSLMSData_Result, DiveSlmsMessageView>(_splist, _list);
            return _list;
        }
    }
}