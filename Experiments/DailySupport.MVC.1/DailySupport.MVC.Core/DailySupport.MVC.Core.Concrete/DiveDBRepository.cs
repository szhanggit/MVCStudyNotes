using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete
{
    public class DiveDBRepository : SqlRepository, IDiveRepository
    {
        public GR_EV_UAT_DIVEEntities Context { get { return (GR_EV_UAT_DIVEEntities)this.context; } }
        public DiveDBRepository(IDiveDbContext context)
        {
            this.context = context;
        }
    }
}
