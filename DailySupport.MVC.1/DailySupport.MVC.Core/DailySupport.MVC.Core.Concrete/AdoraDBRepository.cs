using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete
{
    public class AdoraDBRepository : SqlRepository, IAdoraRepository
    {
        public GR_EV_UAT_ADORAEntities Context { get { return (GR_EV_UAT_ADORAEntities)this.context; } }
        public AdoraDBRepository(IAdoraDbContext context)
        {
            this.context = context;
        }
    }
}
