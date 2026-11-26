using Autofac;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Concrete;
using DailySupport.MVC.Web.Models.Models.Abstract;
using DailySupport.MVC.Web.Models.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC.Web.Infrastructure
{
    public class DataModule : Module
    {
        private string connStr;
        public DataModule(string connString)
        {
            this.connStr = connString;
        }
        protected override void Load(ContainerBuilder builder)
        {
            builder.Register(c => new GR_EV_UAT_MOVEEntities("GR_EV_UAT_MOVEEntities")).As<IMoveDbContext>().InstancePerRequest();
            builder.Register(c => new GR_EV_UAT_ADORAEntities("GR_EV_UAT_ADORAEntities")).As<IAdoraDbContext>().InstancePerRequest();
            builder.Register(c => new GR_EV_UAT_DIVEEntities("GR_EV_UAT_DIVEEntities")).As<IDiveDbContext>().InstancePerRequest();
            //https://autofaccn.readthedocs.io/en/latest/faq/injecting-configured-parameters.html
            //builder.RegisterType<DatabaseProvider>()
            //       .As<IDatabaseProvider>()
            //       .InstancePerRequest();
            //builder.Register(ctx =>
            //{
            //    string db = ctx.Resolve<IDatabaseProvider>().GetDatabase();
            //    return new GR_EV_UAT_MOVEEntities(db);
            //}).As<IDbContext>();

            builder.RegisterType<ConnectionStringProvider>().As<IConnectionStringProvider>().InstancePerRequest();
            builder.RegisterType<SqlRepository>().As<IRepository>().InstancePerRequest();
            builder.RegisterType<MoveDBRepository>().As<IMoveRepository>().InstancePerRequest();
            builder.RegisterType<AdoraDBRepository>().As<IAdoraRepository>().InstancePerRequest();
            builder.RegisterType<DiveDBRepository>().As<IDiveRepository>().InstancePerRequest();
            builder.RegisterType<MoveBatchLogRepository>().As<IMoveBatchLogRepository>().InstancePerRequest();
            builder.RegisterType<AdoraBatchLogRepository>().As<IAdoraBatchLogRepository>().InstancePerRequest();
            builder.RegisterType<DiveEmailMessageRepository>().As<IDiveEmailMessageRepository>().InstancePerRequest();
            builder.RegisterType<DiveSLMSMessageRepository>().As<IDiveSLMSMessageRepository>().InstancePerRequest();
            builder.RegisterType<DictionaryRepository>().As<IDictionaryRepository>().InstancePerRequest();
            builder.RegisterType<ClientQuotationRepository>().As<IClientQuotationRepository>().InstancePerRequest();
            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerRequest();
            builder.RegisterType<PropertiesCopyHelper>().As<IPropertiesCopyHelper>().InstancePerRequest();
            builder.RegisterType<ListTypeConvertingHelper>().As<IListTypeConvertingHelper>().InstancePerRequest();
            builder.RegisterType<MoveBatchLogView>().As<IMoveBatchLogView>().InstancePerRequest();
            builder.RegisterType<AdoraBatchLogView>().As<IAdoraBatchLogView>().InstancePerRequest();
            builder.RegisterType<LogMonitorView>().As<ILogMonitorView>().InstancePerRequest();
            builder.RegisterType<LogMonitor>().As<ILogMonitor>().InstancePerRequest();
            builder.RegisterType<DiveEmailMessageView>().As<IDiveEmailMessageView>().InstancePerRequest();
            builder.RegisterType<DiveSlmsMessageView>().As<IDiveSlmsMessageView>().InstancePerRequest();
            builder.RegisterType<ConvertBasicTypeHelper>().As<IConvertBasicTypeHelper>().InstancePerRequest();
            builder.RegisterType<TopMenuDataView>().As<ITopMenuDataView>().InstancePerRequest();
            builder.RegisterType<MenuItem>().As<IMenuItem>().InstancePerRequest();
            builder.RegisterType<VerticalMenuView>().As<IVerticalMenuView>().InstancePerRequest();
            builder.RegisterType<Menu>().As<IMenu>().InstancePerRequest();
            builder.RegisterType<CQProjectCodeView>().As<ICQProjectCodeView>().InstancePerRequest();
            builder.RegisterType<SelectedAdoraJobLogView>().As<ISelectedAdoraJobLogView>().InstancePerRequest();
            builder.RegisterType<SelectedMoveJobLogView>().As<ISelectedMoveJobLogView>().InstancePerRequest();
            builder.RegisterType<DatabaseProvider>().As<IDatabaseProvider>().InstancePerRequest();
            builder.RegisterType<CQSearchingConditionView>().As<ICQSearchingConditionView>().InstancePerRequest();
            builder.RegisterType<SearchedCQManager>().As<ISearchedCQManager>().InstancePerRequest();
            builder.RegisterType<StringHelper>().As<IStringHelper>().InstancePerRequest();
            builder.RegisterType<BusinessModelReposiotry>().As<IBusinessModelReposiotry>().InstancePerRequest();
            
            base.Load(builder);
        }

    }
}