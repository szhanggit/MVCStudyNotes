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
    public class MoveDBRepository : SqlRepository, IMoveRepository
    {
        public GR_EV_UAT_MOVEEntities Context { get { return (GR_EV_UAT_MOVEEntities)this.context; } }
        public MoveDBRepository(IMoveDbContext context)
        {
            this.context = context;
        }
    }
}
