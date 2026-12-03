using System;
using System.Threading.Tasks;
using System.Web.Http;
using IMU.EPM.System.Api.Providers;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(EPM.WinAuth.Startup))]

namespace EPM.WinAuth
{
  public class Startup
  {
    public void Configuration(IAppBuilder app)
    {
      // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=316888
      app.UseCors(new Microsoft.Owin.Cors.CorsOptions
      {
        CorsEngine = new CorsEngine(),
        PolicyProvider = new CorsPolicyProvider()
      });
      var config = new HttpConfiguration();
      app.UseWebApi(config);
    }
  }
}
