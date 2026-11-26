using DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using e = DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract
{
    public interface IBusinessModelReposiotry
    {
        List<BusinessModelItem> GetBusinessModelItems();
        GR_EV_UAT_MOVEEntities Context { get; }
    }
}
