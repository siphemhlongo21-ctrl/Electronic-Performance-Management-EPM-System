using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Bpm;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE.Interfaces;
using IMU.EPM.System.Data.UnitOfWork;
using SimpleInjector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data
{
  public class DataBootstraper
  {
    public static void Bootstrap(Container container)
    {
      if (container == null) throw new ArgumentNullException("Container cannot be null");

      container.Register<IDataContextEpmAsync, EPMDataContext>(Lifestyle.Scoped);
      container.Register<IDataContextDrlAsync, DrlDataContext>(Lifestyle.Scoped);


      container.Register<IUnitOfWorkEpmAsync, UnitOfWorkEpm>(Lifestyle.Scoped);
      container.Register<IUnitOfWorkDrlAsync, UnitOfWorkDrl>(Lifestyle.Scoped);
      

      container.Register<IDrlRepositoryAsync<DrlEmployee>, RepositoryDrl<DrlEmployee>>();      
      container.Register<IEpmRepositoryAsync<ReviewPeriod>, RepositoryEpm<ReviewPeriod>>();
      container.Register<IEpmRepositoryAsync<ReviewObjective>, RepositoryEpm<ReviewObjective>>();
      container.Register<IEpmRepositoryAsync<Review>, RepositoryEpm<Review>>();
      container.Register<IEpmRepositoryAsync<Competency>, RepositoryEpm<Competency>>();
      container.Register<IEpmRepositoryAsync<ReviewLearningPlan>, RepositoryEpm<ReviewLearningPlan>>();
      container.Register<IEpmRepositoryAsync<ReviewKeyPerformanceArea>, RepositoryEpm<ReviewKeyPerformanceArea>>();
      container.Register<IEpmRepositoryAsync<ReviewIndicator>, RepositoryEpm<ReviewIndicator>>();
      container.Register<IEpmRepositoryAsync<ReviewComment>, RepositoryEpm<ReviewComment>>();
      container.Register<IEpmRepositoryAsync<ReviewApproval>, RepositoryEpm<ReviewApproval>>();
      container.Register<IEpmRepositoryAsync<ReviewFile>, RepositoryEpm<ReviewFile>>();
      container.Register<IEpmRepositoryAsync<ReviewLink>, RepositoryEpm<ReviewLink>>();
      container.Register<IEpmRepositoryAsync<ReviewDelegation>, RepositoryEpm<ReviewDelegation>>();
      container.Register<IEpmRepositoryAsync<ReviewException>, RepositoryEpm<ReviewException>>();
      container.Register<IEpmRepositoryAsync<ReviewExceptionType>, RepositoryEpm<ReviewExceptionType>>();
      container.Register<IEpmRepositoryAsync<BE.EpmUser>, RepositoryEpm<BE.EpmUser>>();
      container.Register<IEpmRepositoryAsync<BE.EpmUserPasswordHistory>, RepositoryEpm<BE.EpmUserPasswordHistory>>();
      container.Register<IEpmRepositoryAsync<BE.NotificationGroup>, RepositoryEpm<BE.NotificationGroup>>();      
      container.Register<IEpmRepositoryAsync<BE.NewCommerNotification>, RepositoryEpm<BE.NewCommerNotification>>();
      container.Register<IEpmRepositoryAsync<BE.Schedule>, RepositoryEpm<BE.Schedule>>();
      container.Register<IEpmRepositoryAsync<BE.CompletedProcess>, RepositoryEpm<BE.CompletedProcess>>();
      container.Register<IEpmRepositoryAsync<BE.EpmUserRole>, RepositoryEpm<BE.EpmUserRole>>();
      container.Register<IEpmRepositoryAsync<BE.PlanApprovalFile>, RepositoryEpm<BE.PlanApprovalFile>>();
      container.Register<IEpmRepositoryAsync<BE.PlanApprovalStage>, RepositoryEpm<BE.PlanApprovalStage>>();
      container.Register<IEpmRepositoryAsync<BE.ReviewDelegationType>, RepositoryEpm<BE.ReviewDelegationType>>();
      container.Register<IEpmRepositoryAsync<BE.ReviewFileUploadLink>, RepositoryEpm<BE.ReviewFileUploadLink>>();
      container.Register<IEpmRepositoryAsync<BE.Client>, RepositoryEpm<BE.Client>>();
      container.Register<IEpmRepositoryAsync<BE.SignIn>, RepositoryEpm<BE.SignIn>>();
      container.Register<IEpmRepositoryAsync<BE.RedirectUri>, RepositoryEpm<BE.RedirectUri>>();
      container.Register<IEpmRepositoryAsync<BE.RefreshToken>, RepositoryEpm<BE.RefreshToken>>();
    }
  }
}
