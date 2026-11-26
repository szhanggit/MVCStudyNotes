using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.DataModel
{
    public class DiveData
    {
        private List<spFetchDiveEmailData_Result> _emailList = null;
        private List<spFetchDiveSLMSData_Result> _slmsList = null;

        public DiveData()
        {
            _emailList = new List<spFetchDiveEmailData_Result>();
            _slmsList = new List<spFetchDiveSLMSData_Result>();
        }

        public List<spFetchDiveEmailData_Result> GetEmailMessageData()
        {
            using (var dataModel = new ER_EV_DBS_DIVEEntities())
            {
                _emailList = dataModel.spFetchDiveEmailData().ToList();
            }

            return _emailList;
        }

        public List<spFetchDiveSLMSData_Result> GetSLMSMessageData()
        {
            using (var dataModel = new ER_EV_DBS_DIVEEntities())
            {
                _slmsList = dataModel.spFetchDiveSLMSData().ToList();
            }

            return _slmsList;
        }
    }

    public partial class ER_EV_DBS_DIVEEntities
    {
        public ER_EV_DBS_DIVEEntities(string connString) : base($"name={connString}")
        {
        }
    }
}
