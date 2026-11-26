using DailySupport.MVC.Data;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Concrete;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading;

namespace DailySupport.MVC.Web.Infrastructure
{
    public class ConfigService
    {
        private ConvertBasicTypeHelper convertBasicTypeHelper;
        private NameValueCollection _appSetting;
        private List<TX2DBSet> _dbSetConnStr;
        private List<string> _moveJobList;
        private List<AdoraJob> _adoraJobList;
        private List<BusinessUnit> _businessUnitList;
        private static readonly Lazy<ConfigService> instance = new Lazy<ConfigService>(() => new ConfigService(), LazyThreadSafetyMode.ExecutionAndPublication);

        private ConfigService()
        {
            _appSetting = new NameValueCollection();
            _dbSetConnStr = new List<TX2DBSet>();
            _moveJobList = new List<string>();
            _adoraJobList = new List<AdoraJob>();
            convertBasicTypeHelper = new ConvertBasicTypeHelper();
            _businessUnitList = new List<BusinessUnit>();

            InitBasicData();
            InitConnectionDictionary();
            InitBUList();
        }


        private void InitBasicData()
        {
            string[] strArr;
            _appSetting = ConfigurationManager.AppSettings;
            foreach (string Key in _appSetting.AllKeys)
            {
                if (Key == ConstantValueService.MoveJobList)
                {
                    _moveJobList = _appSetting[ConstantValueService.MoveJobList].Split(',').ToList();
                }
                else if (Key.Contains(ConstantValueService.AdoraJob) 
                    && (_adoraJobList.Find(item => item.JobId.ToString() == _appSetting[Key]) == null))
                {                    
                    strArr = Key.Split('.');
                    if (strArr.Count() == 2)
                    {
                        string JobName = strArr[1];                        
                        int? index = convertBasicTypeHelper.ConvertStrToInt(_appSetting[Key]);
                        if (index.HasValue)
                        {
                            AdoraJob aj = new AdoraJob();
                            aj.JobName = JobName;
                            aj.JobId = index.Value;
                            _adoraJobList.Add(aj);
                        }
                    }
                }
            }
        }

        private void InitConnectionDictionary()
        {
            string Instance = string.Empty;
            string ConnectionString = string.Empty;
            string[] ConnectionNameArray;            
            ConnectionStringSettingsCollection ConnectionCollection = ConfigurationManager.ConnectionStrings;
            foreach (ConnectionStringSettings item in ConnectionCollection)
            {
                ConnectionNameArray = item.Name.Split('.').ToArray();
                if (ConnectionNameArray.Count() == 3)
                {
                    string BusinessUnit = ConnectionNameArray[0];
                    string DatabaseName = ConnectionNameArray[1];
                    string Index = ConnectionNameArray[2];
                    int? i = convertBasicTypeHelper.ConvertStrToInt(Index);
                    if (i.HasValue)
                    {
                        TX2DBSet tx2DBSet = new TX2DBSet();
                        tx2DBSet.ConnectionName = item.Name;
                        tx2DBSet.ConnectionString = item.ConnectionString;
                        tx2DBSet.BusinessUnit = BusinessUnit;
                        tx2DBSet.DatabaseName = DatabaseName;
                        tx2DBSet.Id = i.Value;
                        _dbSetConnStr.Add(tx2DBSet);
                    }
                }
            }
        }

        private void InitBUList()
        {
            if (_dbSetConnStr.Count > 0)
            {
                foreach (var item in _dbSetConnStr.GroupBy(x => new { x.Id, x.BusinessUnit })
                                    .Select(b => new BusinessUnit
                                    {
                                        BusinessUnitId = b.Key.Id,
                                        BusinessUnitName = b.Key.BusinessUnit
                                    }))
                {
                    BusinessUnit _bu = new BusinessUnit();
                    _bu.BusinessUnitId = item.BusinessUnitId;
                    _bu.BusinessUnitName = item.BusinessUnitName;
                    _businessUnitList.Add(_bu);
                }
            }
        }

        static ConfigService() { }

        public static ConfigService Instance
        {
            get
            {
                return instance.Value;
            }
        }

        public NameValueCollection ApSetting
        {
            get { return _appSetting; }
        }

        public List<TX2DBSet> DBSetConnStr
        {
            get { return _dbSetConnStr; }
        }

        public List<string> MoveJobList
        {
            get { return _moveJobList; }
        }

        public List<AdoraJob> AdoraJobList
        {
            get { return _adoraJobList; }
        }

        public List<BusinessUnit> BusinessUnitList
        {
            get { return _businessUnitList; }
        }
    }

    public class TX2DBSet
    {
        public TX2DBSet()
        {

        }

        public int Id { get; set; }
        public string BusinessUnit { get; set; }
        public string DatabaseName { get; set; }
        public string ConnectionString { get; set; }
        public string ConnectionName { get; set; }
    }

    public class AdoraJob
    {
        public AdoraJob()
        {

        }

        public int JobId { get; set; }
        public string JobName { get; set; }
    }

    public class BusinessUnit
    {
        public BusinessUnit()
        {

        }

        public int BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; }
    }
}