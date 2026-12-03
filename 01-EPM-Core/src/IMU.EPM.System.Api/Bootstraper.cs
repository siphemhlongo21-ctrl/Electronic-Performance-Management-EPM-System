using IMU.EPM.System.Api.Filters;
using IMU.EPM.System.Service.Contracts;
using SimpleInjector;
using SimpleInjector.Lifestyles;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;
using NLog;
using NLog.Config;
using System.Reflection;
using SimpleInjector.Integration.Web;
using System.Web.Http;
using SimpleInjector.Integration.WebApi;

namespace IMU.EPM.System.Api
{
    public static class Bootstraper
    {
        private static Container _container;
        public static Container Container => _container;

        static Bootstraper()
        {
            _container = new Container();
        }
        public static Container Bootstrap(HttpConfiguration config)
        {
            _container.Options.DefaultScopedLifestyle = new AsyncScopedLifestyle();
            _container.RegisterWebApiControllers(config);
            ConfigureLogging();
            System.Service.Bootstraper.Bootstrap(_container);
            _container.Register<ILogger>(LogManager.GetCurrentClassLogger, Lifestyle.Scoped);
            _container.Verify();
            config.DependencyResolver = new SimpleInjectorWebApiDependencyResolver(_container);
            return _container;
        }
        private static void ConfigureLogging()
        {
            //Shared.Logging.IMUStartup.Initialize();
            string fileName = "IMULog.config";
            string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\" + fileName;
            if (!File.Exists(text))
            {
                text = HttpContext.Current.Server.MapPath("~")  + fileName;
            }
            LogManager.Configuration = new XmlLoggingConfiguration(text, ignoreErrors: true);
        }
    }
}