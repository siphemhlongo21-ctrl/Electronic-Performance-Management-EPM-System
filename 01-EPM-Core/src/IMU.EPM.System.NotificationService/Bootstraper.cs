using SimpleInjector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimpleInjector.Lifestyles;
using System.Reflection;
using NLog;
using System.IO;
using IMU.EPM.System.BE.Interfaces;
using IMU.EPM.System.Data;
using IMU.EPM.System.Data.UnitOfWork;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE;

namespace IMU.EPM.System.NotificationService
{
  public class Bootstraper
  {
    private static Container _container;

    public static Container Container { get { return _container; } }

    static Bootstraper()
    {
      _container = new Container();

    }
    public static void Bootstrap()
    {
      _container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle(); 
      _container.Register<IDataContextEpmAsync, EPMDataContext>(Lifestyle.Scoped);
      _container.Register<IDataContextDrlAsync, DrlDataContext>(Lifestyle.Scoped);
      _container.Register<IUnitOfWorkEpmAsync, UnitOfWorkEpm>(Lifestyle.Scoped);
      _container.Register<IUnitOfWorkDrlAsync, UnitOfWorkDrl>(Lifestyle.Scoped);
      _container.Register<IDrlRepositoryAsync<DrlEmployee>, RepositoryDrl<DrlEmployee>>();
      _container.Register<IEpmRepositoryAsync<ReviewPeriod>, RepositoryEpm<ReviewPeriod>>();
      _container.Register<IEpmRepositoryAsync<Review>, RepositoryEpm<Review>>();
      _container.Register<IEpmRepositoryAsync<BE.CompletedProcess>, RepositoryEpm<BE.CompletedProcess>>();
      _container.Register<IEpmRepositoryAsync<BE.NotificationGroup>, RepositoryEpm<BE.NotificationGroup>>();
      _container.Register<IEpmRepositoryAsync<BE.NewCommerNotification>, RepositoryEpm<BE.NewCommerNotification>>();
      _container.Register<IPlanNotifierProcessor, PlanNotifierProcessor>();
      _container.RegisterSingleton<HttpMailerService>();
      Shared.Logging.IMUStartup.Initialize();
      _container.Register<ILogger>(LogManager.GetCurrentClassLogger, Lifestyle.Scoped);
      //_container.Register<ServiceController>();
      //var assembly = Assembly.GetExecutingAssembly();
      //_container.Collection.Register(typeof(INotifier), new List<Assembly> { assembly });
      _container.Register<INotifier, PlanNotifier>();
      _container.Verify();
    }
  }
}
