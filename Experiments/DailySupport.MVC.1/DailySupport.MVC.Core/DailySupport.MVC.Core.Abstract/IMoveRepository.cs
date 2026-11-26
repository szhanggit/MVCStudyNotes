using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract
{
    public interface IMoveRepository : IRepository, IDisposable
    {
        GR_EV_UAT_MOVEEntities Context { get; }
    }
}
