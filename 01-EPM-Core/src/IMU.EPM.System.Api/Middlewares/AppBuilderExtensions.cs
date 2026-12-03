using Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.EPM.System.Api.Middlewares
{
  public static class AppBuilderExtensions
  {
    public static void UseActiveUserOnly(this IAppBuilder app)
    {
      app.Use(typeof(ActiveUserMiddleware));
    }
    public static void UseLogging(this IAppBuilder app)
    {
      app.Use(typeof(LoggingMiddleware));
    }

  }
}