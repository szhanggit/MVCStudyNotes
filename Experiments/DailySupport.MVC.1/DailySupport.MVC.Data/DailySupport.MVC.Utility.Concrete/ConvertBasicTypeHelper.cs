using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Data.DailySupport.MVC.Utility.Concrete
{
    public class ConvertBasicTypeHelper : IConvertBasicTypeHelper
    {
        public ConvertBasicTypeHelper()
        {

        }

        public int? ConvertStrToInt(string numberStr)
        {
            int resultNum = 0;

            bool isParsable = Int32.TryParse(numberStr, out resultNum);
            if (isParsable)
                return resultNum;
            else
                return null;
        }
    }
}
