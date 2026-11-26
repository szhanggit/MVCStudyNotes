using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.DataModel
{
    public class AdoraData
    {
        List<spAdoraCheckingData_Result> _list = null;

        public AdoraData()
        {
            _list = new List<spAdoraCheckingData_Result>();
        }

        public List<spAdoraCheckingData_Result> GetAdoraBatchLogData()
        {
            using (var dataModel = new TW_EV_DBS_ADORAEntities())
            {
                _list = dataModel.spAdoraCheckingData().ToList();
            }

            return _list;
        }
    }

    public partial class TW_EV_DBS_ADORAEntities
    {
        public TW_EV_DBS_ADORAEntities(string connString) : base($"name={connString}")
        {
        }
    }
}
