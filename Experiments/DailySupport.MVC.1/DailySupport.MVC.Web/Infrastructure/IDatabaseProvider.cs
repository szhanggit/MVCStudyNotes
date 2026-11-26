using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace DailySupport.MVC.Web.Infrastructure
{
    public interface IDatabaseProvider
    {
        string GetDatabase();
        void SetDatabaseConnection(DbContext context, int selectedBUId, string DatabaseTypeName);
    }
}
