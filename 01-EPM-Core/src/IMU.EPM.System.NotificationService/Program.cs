using System;
using System.Collections.Generic;
using System.Configuration.Install;
using System.Linq;
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.NotificationService
{
  static class Program
  {
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    static void Main(string[] args)
    {
      if (Environment.UserInteractive)
      {
        if (args != null && args.Length > 0)
        {
          if (args[0].ToLower() == "-install") ManagedInstallerClass.InstallHelper(new string[] { Assembly.GetExecutingAssembly().Location });
          if (args[0].ToLower() == "-uninstall") ManagedInstallerClass.InstallHelper(new string[] { "/u", Assembly.GetExecutingAssembly().Location });
        }
        else
        {
          var service = new NotifierService();
          service.Start();
        }
      }
      else
      {
        ServiceBase[] serviceToRun = new ServiceBase[]
        {
            new NotifierService()
          };
        ServiceBase.Run(serviceToRun);
      }
    }
  }
}
