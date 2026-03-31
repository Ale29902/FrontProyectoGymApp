using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace FrontProyectoFit
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Put specific routes FIRST
            routes.MapRoute(
                name: "RutinaPublica",
                url: "RutinaPublica/Ver",
                defaults: new { controller = "RutinaPublica", action = "Ver" }
            );

            // Put the default route LAST
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Login", action = "Index", id = UrlParameter.Optional }
            );
        }

    }
    
}