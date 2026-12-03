using IMU.EPM.System.Service;
using Microsoft.Owin;
using NLog;
using SimpleInjector.Lifestyles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace IMU.EPM.System.Api.Middlewares
{
  using AppFunc = Func<IDictionary<string, object>, Task>;
  public class LoggingMiddleware
  {
    private readonly AppFunc _next;
    public LoggingMiddleware(AppFunc next)
    {
      _next = next;
    }
    public async Task Invoke(IDictionary<string, object> environment)
    {
      var context = new OwinContext(environment);
      try
      {
        await _next(environment);
      }
      catch (Exception ex)
      {
        using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
        {          
          if (ex.GetType() == typeof(BusinessRuleViolation)) throw;
          ILogger logger = Bootstraper.Container.GetInstance<ILogger>();
          logger.Error(ex, "An error occured.", context.Request);
          context.Response.StatusCode = 500;
          context.Response.ReasonPhrase = "Internal server error.";
          throw new Exception(ex.Message, ex.InnerException);
        }
      }
    }
  }
}