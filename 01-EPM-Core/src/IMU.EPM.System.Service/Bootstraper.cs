using SimpleInjector;
using System;
using IMU.EPM.System.Data;
using IMU.EPM.System.Service.Contracts;


namespace IMU.EPM.System.Service
{
  public class Bootstraper
  {
    public static void Bootstrap(Container container)
    {
      if (container == null) throw new ArgumentNullException("Container cannot be null");

      DataBootstraper.Bootstrap(container);

      container.RegisterSingleton<EpmIdentityContext>();
      container.Register<IClientService, ClientService>();
      container.Register<ISignInService, SignInService>();
      container.Register<IRedirectUriService, RedirectUriService>();
      container.Register<ISecurityService, SecurityService>();
      container.Register<IEmployeeService, EmployeeService>();
      container.Register<IPlanService, PlanService>();
      container.Register<IReviewService, ReviewService>();
      container.Register<IFileService, FileService>();
      container.Register<IReportService, ReportService>();
      container.Register<INotificationService, NotificationService>();
      container.Register<IAdministrationService, AdministrationService>();
      container.RegisterSingleton<MailerService>();
      container.RegisterInstance(new ApplicationUserStore());
      container.RegisterInstance(new ApplicationUserManager(new ApplicationUserStore())
      {
        UserLockoutEnabledByDefault = false,
        PasswordValidator = new PasswordValidator(),
        UserValidator = new UserValidator(new ApplicationUserManager(new ApplicationUserStore()))
      });

    }
  }
}
