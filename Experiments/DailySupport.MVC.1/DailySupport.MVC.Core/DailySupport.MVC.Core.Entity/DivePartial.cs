using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Entity
{
    public partial class GR_EV_UAT_DIVEEntities : DbContext, IDiveDbContext
    {
        public GR_EV_UAT_DIVEEntities(string connString) : base($"name={connString}")
        {
        }

        public new IDbSet<TEntity> Set<TEntity>() where TEntity : class
        {
            return base.Set<TEntity>();

        }
    }
}
