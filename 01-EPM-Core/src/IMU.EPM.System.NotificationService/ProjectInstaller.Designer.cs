namespace IMU.EPM.System.NotificationService
{
  partial class ProjectInstaller
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private global::System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.serviceProcessInstaller1 = new global::System.ServiceProcess.ServiceProcessInstaller();
      this.serviceInstaller1 = new global::System.ServiceProcess.ServiceInstaller();
      // 
      // serviceProcessInstaller1
      // 
      this.serviceProcessInstaller1.Account = global::System.ServiceProcess.ServiceAccount.LocalSystem;
      this.serviceProcessInstaller1.Password = null;
      this.serviceProcessInstaller1.Username = null;
      // 
      // serviceInstaller1
      // 
      this.serviceInstaller1.Description = "For use by IMU to generate notifications for Electronic Performance Management";
      this.serviceInstaller1.DisplayName = "IMU.EPM.System.NotificationService";
      this.serviceInstaller1.ServiceName = "IMU.EPM.System.NotificationService";
      this.serviceInstaller1.StartType = global::System.ServiceProcess.ServiceStartMode.Automatic;
      this.serviceInstaller1.AfterInstall += new global::System.Configuration.Install.InstallEventHandler(this.serviceInstaller1_AfterInstall);
      // 
      // ProjectInstaller
      // 
      this.Installers.AddRange(new global::System.Configuration.Install.Installer[] {
            this.serviceProcessInstaller1,
            this.serviceInstaller1});

    }

    #endregion

    private global::System.ServiceProcess.ServiceProcessInstaller serviceProcessInstaller1;
    private global::System.ServiceProcess.ServiceInstaller serviceInstaller1;
  }
}