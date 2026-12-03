using SimpleInjector;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IMU.EPM.System.NotificationService
{ 
  public class ServiceController
  {
    private CancellationTokenSource _tokenSource;
    private readonly IEnumerable<INotifier> _notifiers;
    private readonly Container _container;
    public ServiceController(IEnumerable<INotifier> notifiers)
    {
      _notifiers = notifiers;
    }

    public void Start()
    {
      _tokenSource = new CancellationTokenSource();
      foreach (INotifier notifier in _notifiers)
      {
        notifier.Begin(_tokenSource.Token);
      }

    }

    public void Stop()
    {
      if (_tokenSource != null && !_tokenSource.IsCancellationRequested)
      {
        _tokenSource.Cancel();
      }
    }

    public void PutThreadSleep()
    {
      decimal _runningTime = Convert.ToDecimal(GetStartTime("Start") - DateTime.Now);
      if (_runningTime <= 1)
      {
        Stop();
        Thread.Sleep(5000);
        Start();
      }
    }

    private static DateTime GetStartTime(string Start)
    {
      Process[] processes = Process.GetProcessesByName(Start);
      if (processes.Length == 0)
        throw new ApplicationException(string.Format("Process {0} is not running.", Start));
      DateTime retVal = DateTime.Now;
      foreach (Process p in processes)
        if (p.StartTime < retVal)
          retVal = p.StartTime;

      return retVal;
    }
  }
}
