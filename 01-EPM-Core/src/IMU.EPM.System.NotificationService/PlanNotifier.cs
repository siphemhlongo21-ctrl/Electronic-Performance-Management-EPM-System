using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IMU.EPM.System.NotificationService
{
  public class PlanNotifier : INotifier
  {
    private CancellationToken _token;
    private readonly ILogger _logger;
    private readonly IPlanNotifierProcessor _processor;

    public PlanNotifier(ILogger logger
      , IPlanNotifierProcessor processor)
    {
      _logger = logger;
      _processor = processor;
    }

    public void Begin(CancellationToken token)
    {
      _logger.Info("Starting Plan Notifier.");
      _token = token;
      Process();
    }

    public void Process()
    {
      bool cancelled = false;
      do
      {
        try
        {
          _token.ThrowIfCancellationRequested();
          _processor.Process();
          WaitHandle.WaitAny(new WaitHandle[] { _token.WaitHandle }, 2000);
        }
        catch (OperationCanceledException)
        {
          _logger.Info("Plan Notifier is cancelled.");
          cancelled = true;
        }
        catch (Exception ex)
        {
          _logger.Error(ex, "Plan Notifier Error.");
        }
      } while (!cancelled);
    }
  }
}
