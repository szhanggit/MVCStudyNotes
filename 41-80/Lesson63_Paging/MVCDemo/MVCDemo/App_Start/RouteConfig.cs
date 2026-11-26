using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace MVCDemo
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{searchBy}",
                defaults: new { controller = "Home", action = "Index", searchBy = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Route1",
                url: "{controller}/{action}/{searchBy}/{search}",
                defaults: new { controller = "Home", action = "Index", searchBy = UrlParameter.Optional, search = UrlParameter.Optional }
            );
        }
    }
}
