using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace LedxApp.WebApi
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services

            // Web API routes
            config.MapHttpAttributeRoutes();


            config.Routes.MapHttpRoute(
                "Blog",                                        // Route name
                 //"BitrixData/{entryData}",                   // URL with parameters
                "{entryData}",                                // URL with parameters
                new { controller = "ShortLink", action = "Entry" }  // Parameter defaults
            );


            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{obj}",
                defaults: new { obj = RouteParameter.Optional }
             );
        }
    }
}
