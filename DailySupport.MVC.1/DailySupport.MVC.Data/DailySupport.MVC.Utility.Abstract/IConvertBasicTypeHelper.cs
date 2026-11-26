using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract
{
    public interface IConvertBasicTypeHelper
    {
        int? ConvertStrToInt(string numberStr);
    }
}
