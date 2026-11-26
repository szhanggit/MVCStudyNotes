using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using e = DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract
{
    public interface IDictionaryRepository
    {
        List<e.Dictionary> GetDictionary(string Cateogry);
        GR_EV_UAT_MOVEEntities Context { get; }
    }
}
