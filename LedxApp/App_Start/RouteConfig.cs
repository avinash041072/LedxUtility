using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace LedxApp
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            //routes.MapRoute(
            //    "Blog",                                                 // Route name
            //    "BitrixData/{entryData}",                                // URL with parameters
            //    new { controller = "BitrixData", action = "Entry" }  // Parameter defaults
            //);

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "UserLogin", id = UrlParameter.Optional }
            );
        }
    }
}
