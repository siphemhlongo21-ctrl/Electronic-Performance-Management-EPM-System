using IMU.EPM.System.Api.Handlers;
using IMU.EPM.System.Api.Loggers;
using IMU.EPM.System.Api.Middlewares;
using IMU.EPM.System.Api.Providers;
using Microsoft.Owin;
using Microsoft.Owin.Cors;
using Owin;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;

[assembly: OwinStartup(typeof(IMU.EPM.System.Api.Startup))]
namespace IMU.EPM.System.Api
{
  public partial class Startup
  {
    public void Configuration(IAppBuilder app)
    {
      var config = new HttpConfiguration();
      Bootstraper.Bootstrap(config);
      //Bootstraper.Seed();
      app.UseLogging();
      config.Services.Replace(typeof(IExceptionHandler), new EpmExceptionHandler());
      //config.Services.Replace(typeof(IExceptionLogger), new EpmExceptionLogger());

      ConfigureAuth(app);
      WebApiConfig.Register(config);
      var corsOptions = new CorsOptions
      {
        PolicyProvider = new Providers.CorsPolicyProvider(),
        CorsEngine = new CorsEngine()
      };
      app.UseCors(corsOptions);
      app.UseActiveUserOnly();
      app.UseWebApi(config);
    }
  }
}