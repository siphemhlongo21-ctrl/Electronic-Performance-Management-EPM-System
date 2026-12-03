using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.Threading.Tasks;

namespace IMU.EPM.System.NotificationService
{
  [RunInstaller(true)]
  public partial class ProjectInstaller : global::System.Configuration.Install.Installer
  {
    public ProjectInstaller()
    {
      InitializeComponent();
    }

    private void serviceInstaller1_AfterInstall(object sender, InstallEventArgs e)
    {
      using (var serviceController = new global::System.ServiceProcess.ServiceController(serviceInstaller1.ServiceName))
      {
        serviceController.Start();
      }

    }
  }
}
