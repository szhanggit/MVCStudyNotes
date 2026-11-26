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
    public class DiveEmailMessageView : IDiveEmailMessageView
    {
        private IDiveEmailMessageRepository diveEmailMessageRepository;
        private IConnectionStringProvider conProvider;
        private IListTypeConvertingHelper listTypeConvertingHelper;
        private List<spFetchDiveEmailData_Result> _splist;
        private List<DiveEmailMessageView> _list;
        private IDatabaseProvider databaseProvider;

        public DiveEmailMessageView()
        {

        }

        public DiveEmailMessageView(
            IDiveEmailMessageRepository diveEmailMessageRepository,
            IConnectionStringProvider conProvider,
            IListTypeConvertingHelper listTypeConvertingHelper,
            IDatabaseProvider databaseProvider)
        {
            this.diveEmailMessageRepository = diveEmailMessageRepository;
            this.conProvider = conProvider;
            this.listTypeConvertingHelper = listTypeConvertingHelper;
            this.databaseProvider = databaseProvider;
            _splist = new List<spFetchDiveEmailData_Result>();
            _list = new List<DiveEmailMessageView>();
        }

        public Nullable<int> TaskId { get; set; }
        public Nullable<int> MessageStatus { get; set; }
        public Nullable<int> MessageLocalId { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> SentOn { get; set; }
        public string Comment { get; set; }

        public List<DiveEmailMessageView> GetDiveEmailMessageData(int selectedBUId)
        {
            databaseProvider.SetDatabaseConnection(diveEmailMessageRepository.Context, selectedBUId, ConstantValueService.DIVE);
            _splist = diveEmailMessageRepository.GetCheckedDiveEmailMessageLogData();
            listTypeConvertingHelper.ConvertList<spFetchDiveEmailData_Result, DiveEmailMessageView>(_splist, _list);
            return _list;
        }
    }
}