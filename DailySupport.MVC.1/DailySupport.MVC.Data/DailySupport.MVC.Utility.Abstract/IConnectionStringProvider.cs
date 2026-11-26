using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract
{
    public interface IConnectionStringProvider
    {
        void ChangeDatabase(DbContext source, string configConnectionStringName);
    }
}
