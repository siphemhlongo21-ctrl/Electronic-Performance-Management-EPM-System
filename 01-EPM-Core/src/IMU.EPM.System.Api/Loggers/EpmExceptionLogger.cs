using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.ExceptionHandling;
using IMU.EPM.System.Service;
namespace IMU.EPM.System.Api.Loggers
{
  public class EpmExceptionLogger: IExceptionLogger
  {
    private readonly Logger _logger = LogManager.GetCurrentClassLogger();
    public bool ShouldLog(ExceptionLoggerContext context)
    {
      if (context.Exception.GetType() == typeof(BusinessRuleViolation)) return false;
      return true;
    }

    public void Log(ExceptionLoggerContext context)
    {
      if (context.Exception.GetType() == typeof(BusinessRuleViolation)) return;
      _logger.Error(context.Exception, "An error occured:- Request: {0}", context.Request);
    }

    public Task LogAsync(ExceptionLoggerContext context, CancellationToken cancellationToken)
    {
      if (context.Exception.GetType() == typeof(BusinessRuleViolation)) return Task.FromResult(0);
      _logger.Error(context.Exception, "An error occured:- Request: {0}", context.Request);
      return Task.FromResult(0);
    }
  }
}