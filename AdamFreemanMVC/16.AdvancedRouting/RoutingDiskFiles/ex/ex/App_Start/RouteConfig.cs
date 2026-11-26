using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ex
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.RouteExistingFiles = true;
            routes.MapMvcAttributeRoutes();

            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute("DiskFile", "Content/StaticContent.html",
            new
            {
                controller = "Customer",
                action = "List",
            });

            routes.MapRoute("MyRoute", "{controller}/{action}", null,
            new[] { "UrlsAndRoutes.Controllers" });
            routes.MapRoute("MyOtherRoute", "App/{action}", new
            {
                controller = "Home"
            },
            new[] { "UrlsAndRoutes.Controllers" });
        }
    }
}
