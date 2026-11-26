using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace DailySupport.MVC.Web.Infrastructure
{
    public class DatabaseProvider : IDatabaseProvider
    {
        private IConnectionStringProvider conProvider;

        public DatabaseProvider(IConnectionStringProvider conProvider)
        {
            this.conProvider = conProvider;
        }

        public string GetDatabase()
        {
            if (HttpContext.Current.Items["Database"] != null)
            {
                string temp = HttpContext.Current.Items["Database"].ToString();
                return temp;
            }
            else
            {
                return "GR_EV_UAT_MOVEEntities";
            }
        }

        public void SetDatabaseConnection(DbContext context, int selectedBUId, string DatabaseTypeName)
        {
            TX2DBSet db = ConfigService.Instance.DBSetConnStr.Find(
            item => item.Id == selectedBUId
            && item.DatabaseName == DatabaseTypeName);

            conProvider.ChangeDatabase(context, db.ConnectionName);
        }
    }
}