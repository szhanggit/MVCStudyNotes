using Autofac;
using Autofac.Integration.Mvc;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete;
using DailySupport.MVC.Web.Infrastructure;
using System.Web.Mvc;

namespace DailySupport.MVC.Web
{
    public class AutofacConfig
    {
        public static void ConfigureContainer()
        {
            var builder = new ContainerBuilder();

            // Register dependencies in controllers
            builder.RegisterControllers(typeof(MvcApplication).Assembly);

            // Register dependencies in filter attributes
            builder.RegisterFilterProvider();

            // Register dependencies in custom views
            builder.RegisterSource(new ViewRegistrationSource());

            // Register our Data dependencies
            builder.RegisterModule(new DataModule("GR_EV_UAT_MOVEEntities"));

            var container = builder.Build();

            // Set MVC DI resolver to use our Autofac container
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
        }
    }
}