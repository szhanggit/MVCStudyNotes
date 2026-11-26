using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.DataModel
{
    public class MoveData
    {
        List<spMoveCheckingData_Result> _list = null;

        public MoveData()
        {
            _list = new List<spMoveCheckingData_Result>();
        }

        public List<spMoveCheckingData_Result> GetMoveBatchLogData()
        {
            using (var dataModel = new TW_EV_DBS_MOVEEntities())
            {
                _list = dataModel.spMoveCheckingData().ToList();
            }

            return _list;
        }
    }

    public partial class TW_EV_DBS_MOVEEntities
    {
        public TW_EV_DBS_MOVEEntities(string connString) : base($"name={connString}")
        {
        }
    }
}
