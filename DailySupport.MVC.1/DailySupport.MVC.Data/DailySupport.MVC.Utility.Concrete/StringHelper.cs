using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Data.DailySupport.MVC.Utility.Concrete
{
    public class StringHelper : IStringHelper
    {
        public StringHelper()
        {

        }

        public bool IsNotEmpty(string str)
        {
            if (!string.IsNullOrEmpty(str) && !string.IsNullOrWhiteSpace(str))
            {
                return true;
            }

            return false;
        }
    }
}
