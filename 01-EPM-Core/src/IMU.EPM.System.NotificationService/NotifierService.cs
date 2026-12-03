using NLog;
using SimpleInjector.Lifestyles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IMU.EPM.System.NotificationService
{
  partial class NotifierService : ServiceBase
  {
    private ServiceController _serviceController;
    private readonly CancellationTokenSource _tokenSource;
    public NotifierService()
    {
      InitializeComponent();
      _tokenSource = new CancellationTokenSource();     
    }

    public void Start()
    {
      Bootstraper.Bootstrap();
      using (ThreadScopedLifestyle.BeginScope(Bootstraper.Container))
      {
        INotifier notifier = Bootstraper.Container.GetInstance<INotifier>();
        notifier.Begin(_tokenSource.Token);
      }
      
      //IEnumerable<INotifier> notifiers = Bootstraper.Container.GetAllInstances<INotifier>();
      //foreach(INotifier notifier in notifiers)
      //{
      //  notifier.Begin(_tokenSource.Token);
      //}
    }

    protected override void OnStart(string[] args)
    {
      var serviceTask = new Task(Start, _tokenSource.Token, TaskCreationOptions.LongRunning);
      serviceTask.Start();
    }

    protected override void OnStop()
    {  
      if(_tokenSource != null && _tokenSource.IsCancellationRequested)
      {
        _tokenSource.Cancel();
      }
    }
  }
}
