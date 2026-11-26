using ex.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Routing.Constraints;
using System.Web.Routing;

namespace ex
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute("ShopSchema2", "Shop/OldAction",
            new { controller = "Home", action = "Index" });//http://localhost:59324/Shop/OldAction

            routes.MapRoute("ShopSchema", "Shop/{action}",//http://localhost:59324/Shop/Index
            new { controller = "Home" });

            routes.MapRoute("", "X{controller}/{action}");//http://localhost:59324/XHome/Index

            routes.MapRoute("MyRoute", "{controller}/{action}");            

            routes.MapRoute("", "Public/{controller}/{action}", 
                new { controller = "Home", action = "Index" });//http://localhost:59324/Public/Home/Index

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );

            routes.MapRoute("MyRoute2", "{controller}/{action}/{id}/{*catchall}",
                new
                {
                    controller = "Home",
                    action = "Index",
                    id = UrlParameter.Optional,
                    catchall = UrlParameter.Optional
                }, 
                new {
                    controller = "^H.*",
                    //action = "Index|About",
                    httpMethod = new HttpMethodConstraint("GET"),
                    id = new RangeRouteConstraint(10, 20),
                    customConstraint = new UserAgentConstraint("Chrome")
                });
        }
    }
}
