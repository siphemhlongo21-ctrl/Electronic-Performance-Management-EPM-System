using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using IMU.EPM.System.Data.Repositories;
using Newtonsoft.Json;
using NLog;
using System.Data.Entity;
using IMU.EPM.System.BE.Drl;

namespace IMU.EPM.System.NotificationService
{
  public class PlanNotifierProcessor : IPlanNotifierProcessor
  {
    private readonly ILogger _logger;
    private readonly IDrlRepositoryAsync<DrlEmployee> _employeeRepository;
    private readonly IEpmRepositoryAsync<BE.CompletedProcess> _completedProcessRepository;
    private readonly IEpmRepositoryAsync<BE.NotificationGroup> _notificationGroupRepository;
    private readonly IEpmRepositoryAsync<ReviewPeriod> _periodRepository;
    private readonly IEpmRepositoryAsync<BE.NewCommerNotification> _newCommerNotificationRepository;
    private readonly IEpmRepositoryAsync<Review> _reviewRepository;
    private readonly IUnitOfWorkEpmAsync _epmUnitOfWork;
    private readonly int _notificationLoad;
    private readonly HttpMailerService _mailerService;
    private readonly string _fromEmailAddress;

    public PlanNotifierProcessor(IUnitOfWorkEpmAsync epmUnitOfWork
      , IEpmRepositoryAsync<BE.CompletedProcess> completedProcessRepository
      , IEpmRepositoryAsync<BE.NotificationGroup> notificationGroupRepository
      , IDrlRepositoryAsync<DrlEmployee> employeeRepository
      , IEpmRepositoryAsync<ReviewPeriod> periodRepository
      , IEpmRepositoryAsync<BE.NewCommerNotification> newCommerNotificationRepository
      , IEpmRepositoryAsync<Review> reviewRepository
      , HttpMailerService mailerService
      , ILogger logger)
    {
      _completedProcessRepository = completedProcessRepository;
      _notificationGroupRepository = notificationGroupRepository;
      _epmUnitOfWork = epmUnitOfWork;
      _employeeRepository = employeeRepository;
      _periodRepository = periodRepository;
      _newCommerNotificationRepository = newCommerNotificationRepository;
      _reviewRepository = reviewRepository;
      _logger = logger;
      _mailerService = mailerService;
      _notificationLoad = Int32.Parse(ConfigurationManager.AppSettings["NotificationsLoad"]);
      _fromEmailAddress = ConfigurationManager.AppSettings["FromEmailAddress"];
    }

    public BE.CompletedProcess GetCompletedProcess(ProcessTypeEnum processType)
    {
      ReviewPeriod activePeriod = _periodRepository.GetActiveReviewPeriod();
      switch (processType)
      {
        case ProcessTypeEnum.Extractemployees:
          return _completedProcessRepository
                  .Queryable()
                  .FirstOrDefault(p => DbFunctions.TruncateTime(p.LastUpdated) == DateTime.Today && p.ProcessTypeId == processType && p.NotificationStateId == NotificationStateEnum.Completed);
        case ProcessTypeEnum.Midterm:
        case ProcessTypeEnum.Final:
        case ProcessTypeEnum.Plancreation:
          if (activePeriod == null) return null;
          return _completedProcessRepository
                  .Queryable()
                  .FirstOrDefault(p => p.ProcessTypeId == processType && (p.NotificationStateId == NotificationStateEnum.Completed || p.NotificationStateId == NotificationStateEnum.Completedwitherrors) && p.ReviewPeriodId == activePeriod.ReviewPeriodId);
        case ProcessTypeEnum.Newcommer:
          return _completedProcessRepository
                  .Queryable()
                  .FirstOrDefault(p => p.ProcessTypeId == processType && (p.NotificationStateId == NotificationStateEnum.Completed || p.NotificationStateId == NotificationStateEnum.Completedwitherrors) && DbFunctions.TruncateTime(p.LastUpdated) == DateTime.Today);
      }
      return null;
    }

    public void Process()
    {
      NotificationGroupExtractionProcess();
      NotifyManagerForNewCommerPlanCreation();
      ProcessManagerNotifications(ProcessTypeEnum.Plancreation);
      ProcessManagerNotifications(ProcessTypeEnum.Midterm);
      ProcessManagerNotifications(ProcessTypeEnum.Final);
    }

    private void NotificationGroupExtractionProcess()
    {
      if (!CanProcessRun(ProcessTypeEnum.Extractemployees)) return;

      _logger.Info($"Plan Notifier Process Starting - NotificationGroupExtractionProcess()");

      IEnumerable<BE.Drl.DrlEmployee> notificationEmployees = _employeeRepository.ExtractEmployeesForNotification().ToList();
      ReviewPeriod activePeriod = _periodRepository.GetActiveReviewPeriod();
      var completedProcessUpdate = new CompletedProcess
      {
        ProcessTypeId = ProcessTypeEnum.Extractemployees,
        NotificationStateId = NotificationStateEnum.Completed,
        ReviewPeriodId = activePeriod.ReviewPeriodId
      };

      try
      {
        _notificationGroupRepository.AddEmployeesForNotification(notificationEmployees);
      }
      catch (Exception ex)
      {
        _logger.Error(ex, "Plan Notifier Process - NotificationGroupExtractionProcess() Error.");
        completedProcessUpdate.Message = JsonConvert.SerializeObject(ex);
        completedProcessUpdate.NotificationStateId = NotificationStateEnum.Failed;
      }
      finally
      {
        _logger.Info($"Plan Notifier Process Completed - NotificationGroupExtractionProcess()");
        CompleteProcess(completedProcessUpdate);
      }

    }

    private void ProcessManagerNotifications(ProcessTypeEnum processType)
    {
      if (!CanProcessRun(processType)) return;

      IEnumerable<NotificationGroup> managersForNotification = _notificationGroupRepository.GetManagers();      
      int count = managersForNotification.Count();

      _logger.Info($"Plan Notifier Process Starting - ProcessManagerNotifications() for step: { processType.ToString() }");

      ReviewPeriod activePeriod = _periodRepository.GetActiveReviewPeriod();
      var completedProcessUpdate = new CompletedProcess
      {
        ProcessTypeId = processType,
        NotificationStateId = NotificationStateEnum.Completed,
        ReviewPeriodId = activePeriod.ReviewPeriodId
      };

      int iterations = count % _notificationLoad == 0 ? 0 : 1;
      iterations += count / _notificationLoad;

      for (int i = 0; i < iterations; i++)
      {
        List<NotificationGroup> notificationBatch = managersForNotification
         .OrderBy(n => n.FirstName)
         .Skip(i * _notificationLoad)
         .Take(_notificationLoad).ToList();

        BulkNotification bulkNotification = SetBatch(processType, notificationBatch, activePeriod);
        if (bulkNotification == null) break;
        try
        {
          _mailerService.SendBulk(bulkNotification);
        }
        catch (Exception ex)
        {
          _logger.Error(ex, "Plan Notifier Process - ProcessManagerNotifications() Send Notification Error.");
          if (String.IsNullOrWhiteSpace(completedProcessUpdate.Message))
          {
            completedProcessUpdate.Message = JsonConvert.SerializeObject(ex);
          }
          else
          {
            completedProcessUpdate.Message += JsonConvert.SerializeObject(ex);
          }

          completedProcessUpdate.NotificationStateId = NotificationStateEnum.Completedwitherrors;
        }
      }
      _logger.Info($"Plan Notifier Process Complete - ProcessManagerNotifications() for step: { processType.ToString() }");
      CompleteProcess(completedProcessUpdate);
    }

    private void NotifyManagerForNewCommerPlanCreation()
    {
      if (!CanProcessRun(ProcessTypeEnum.Newcommer)) return;

      BE.ReviewPeriod activePeriod = _periodRepository.GetActiveReviewPeriod();
      if (activePeriod == null) return;

      _logger.Info("Plan Notifier Process Starting - NotifyManagerForNewCommerPlanCreation()");

      List<string> notifiedNewCommers = _newCommerNotificationRepository.Queryable().Select(n => n.EmployeeServiceNumber).Distinct().ToList();
      List<string> activePeriodReviewServiceNumbers = _reviewRepository.Queryable().Where(r => r.ReviewPeriodId == activePeriod.ReviewPeriodId).Select(r => r.ServiceNumber).ToList();
      notifiedNewCommers.AddRange(activePeriodReviewServiceNumbers);
      
      IEnumerable<NotificationGroup> employeeNewCommers = _notificationGroupRepository
        .Queryable()
        .Where(n => n.DateEngaged > activePeriod.PlanCreationEndDate && n.DateEngaged < activePeriod.FinalReviewStartDate && !notifiedNewCommers.Contains(n.ServiceNumber));
      
      List<NewCommerNotification> newCommers = new List<NewCommerNotification>();

      foreach (NotificationGroup employeeNewCommer in employeeNewCommers)
      {
        newCommers.Add(new NewCommerNotification
        {
          EmployeeServiceNumber = employeeNewCommer.ServiceNumber,
          ManagerServiceNumber = employeeNewCommer.ManagerServiceNumber,
          ReviewPeriodId = activePeriod.ReviewPeriodId,
          Deleted = false,
          Relayed = false
        });
      }

      var completedProcessUpdate = new CompletedProcess
      {
        ProcessTypeId = ProcessTypeEnum.Newcommer,
        NotificationStateId = NotificationStateEnum.Completed,
        ReviewPeriodId = activePeriod.ReviewPeriodId

      };

      int count = newCommers.Count();

      int iterations = count % _notificationLoad == 0 ? 0 : 1;
      iterations += count / _notificationLoad;

      for (var i = 0; i < iterations; i++)
      {
        List<NewCommerNotification> notificationBatch = newCommers.OrderBy(n => n.EmployeeServiceNumber).Take(_notificationLoad).Skip(i * _notificationLoad).ToList();

        if (!notificationBatch.Any()) break;

        BE.BulkNotification notification = SetNewCommerBatch(notificationBatch, activePeriod);
        try
        {
          _mailerService.SendBulk(notification);
          _newCommerNotificationRepository.InsertRange(notificationBatch);
          _epmUnitOfWork.SaveChanges();
        }
        catch (Exception ex)
        {
          _logger.Error(ex, "Plan Notifier Process - NotifyManagerForNewCommerPlanCreation() Send Notification Error.");
          if (String.IsNullOrWhiteSpace(completedProcessUpdate.Message))
          {
            completedProcessUpdate.Message = JsonConvert.SerializeObject(ex);
          }
          else
          {
            completedProcessUpdate.Message += JsonConvert.SerializeObject(ex);
          }

          completedProcessUpdate.NotificationStateId = NotificationStateEnum.Completedwitherrors;
        }
      }
      _logger.Info($"Plan Notifier Process Complete - NotifyManagerForNewCommerPlanCreation()");
      CompleteProcess(completedProcessUpdate);
    }

    private BulkNotification SetBatch(ProcessTypeEnum processType, List<NotificationGroup> notificationBatch, ReviewPeriod period)
    {
      BulkNotification bulkNotification = null;

      switch (processType)
      {
        case ProcessTypeEnum.Plancreation:
          bulkNotification = new BulkNotification { Emails = new List<Notification>() };
          notificationBatch.ForEach(batch =>
          {
            var notification = new Notification
            {
              To = new string[] { batch.Email },
              From = _fromEmailAddress,
              Subject = String.Format(MailResource.PlanCreationEmailSubject, period.Period),
              Body = String.Format(MailResource.PlanCreationEmailBody,
              batch.FirstName,
              batch.Surname,
              period.PlanCreationEndDate.ToShortDateString()
              )
            };
            bulkNotification.Emails.Add(notification);
          });
          break;
        case ProcessTypeEnum.Midterm:
          bulkNotification = new BulkNotification { Emails = new List<Notification>() };
          notificationBatch.ForEach(batch =>
          {
            var notification = new Notification
            {
              To = new string[] { batch.Email },
              From = _fromEmailAddress,
              Subject = String.Format(MailResource.MidtermEmailSubject, period.Period),
              Body = String.Format(MailResource.MidtermEmailBody,
              Helper.ToCamelCase(batch.FirstName),
              Helper.ToCamelCase(batch.Surname),
              period.MidTermReviewEndDate.ToShortDateString()
              )
            };
            bulkNotification.Emails.Add(notification);
          });
          break;
        case ProcessTypeEnum.Final:
          bulkNotification = new BulkNotification { Emails = new List<Notification>() };
          notificationBatch.ForEach(batch =>
          {
            var notification = new Notification
            {
              To = new string[] { batch.Email },
              From = _fromEmailAddress,
              Subject = String.Format(MailResource.FinalEmailSubject, period.Period),
              Body = String.Format(MailResource.FinalEmailBody,
              Helper.ToCamelCase(batch.FirstName),
              Helper.ToCamelCase(batch.Surname),
              period.FinalReviewEndDate.ToShortDateString()
              )
            };
            bulkNotification.Emails.Add(notification);
          });
          break;
        case ProcessTypeEnum.Newcommer:
          bulkNotification = new BulkNotification { Emails = new List<Notification>() };
          notificationBatch.ForEach(batch =>
          {
            var notification = new Notification
            {
              To = new string[] { batch.Email },
              From = _fromEmailAddress,
              Subject = String.Format(MailResource.FinalEmailSubject, period.Period),
              Body = String.Format(MailResource.FinalEmailBody,
              Helper.ToCamelCase(batch.FirstName),
              Helper.ToCamelCase(batch.Surname),
              period.FinalReviewEndDate.ToShortDateString()
              )
            };
            bulkNotification.Emails.Add(notification);
          });
          break;
      }
      return bulkNotification;
    }

    private BulkNotification SetNewCommerBatch(List<NewCommerNotification> newCommerNotificationBatches, ReviewPeriod period)
    {
      BulkNotification bulkNotification = null;
      foreach (var newCommerBatch in newCommerNotificationBatches)
      {
        BE.Drl.DrlEmployee employee = _employeeRepository.GetByServiceNumber(newCommerBatch.EmployeeServiceNumber);
        if (employee == null) break;

        BE.NotificationGroup manager = _notificationGroupRepository.Queryable().FirstOrDefault(n => n.ServiceNumber == newCommerBatch.ManagerServiceNumber);
        if (manager == null) break;

        bulkNotification = new BulkNotification { Emails = new List<Notification>() };

        var notification = new Notification
        {
          To = new string[] { manager.Email },
          From = _fromEmailAddress,
          Subject = String.Format(MailResource.PlanCreationNewCommerEmailSubject, period.Period),
          Body = String.Format(MailResource.PlanCreationNewCommerEmailBody,
              Helper.ToCamelCase(manager.FirstName),
              Helper.ToCamelCase(manager.Surname),
              Helper.ToCamelCase(employee.FirstName),
              Helper.ToCamelCase(employee.Surname)
              )
        };

        bulkNotification.Emails.Add(notification);
        newCommerBatch.Notification = notification.Body;
      }
      return bulkNotification;
    }

    private bool CanProcessRun(ProcessTypeEnum processType)
    {      
      CompletedProcess extractionProcess = GetCompletedProcess(ProcessTypeEnum.Extractemployees);
      ReviewPeriod activePeriod = _periodRepository.GetActiveReviewPeriod();
      var canRun = bool.Parse(ConfigurationManager.AppSettings["SendNotifications"]);
      if (!canRun) return canRun;
      if (activePeriod == null) canRun = false;
      switch (processType)
      {
        case ProcessTypeEnum.Extractemployees:
          if (extractionProcess != null) canRun = false;
          break;
        case ProcessTypeEnum.Plancreation:
          if (extractionProcess == null) canRun = false;
          if (activePeriod != null)
          {
            var today = DateTime.Today;
            if (today < activePeriod.PlanCreationStartDate || today > activePeriod.PlanCreationEndDate) canRun = false;
          }
          CompletedProcess planCreationProcess = GetCompletedProcess(processType);
          if (planCreationProcess != null) canRun = false;

          break;
        case ProcessTypeEnum.Midterm:
          if (extractionProcess == null) canRun = false;
          if (activePeriod != null)
          {
            var today = DateTime.Today;
            if (today < activePeriod.MidTermReviewStartDate || today > activePeriod.MidTermReviewEndDate) canRun = false;
          }
          CompletedProcess midtermProcess = GetCompletedProcess(processType);
          if (midtermProcess != null) canRun = false;

          break;
        case ProcessTypeEnum.Final:
          if (extractionProcess == null) canRun = false;
          if (activePeriod != null)
          {
            var today = DateTime.Today;
            if (today < activePeriod.FinalReviewStartDate || today > activePeriod.FinalReviewEndDate) canRun = false;
          }
          CompletedProcess finalProcess = GetCompletedProcess(processType);
          if (finalProcess != null) canRun = false;
          break;
        case ProcessTypeEnum.Newcommer:
          if (extractionProcess == null) canRun = false;
          CompletedProcess newCommerProcess = GetCompletedProcess(processType);
          if (newCommerProcess != null) canRun = false;
          break;
      }

      return canRun;
    }

    private void CompleteProcess(CompletedProcess completedProcess)
    {
      completedProcess.LastUpdated = DateTime.Now;
      _completedProcessRepository.Insert(completedProcess);
      _epmUnitOfWork.SaveChanges();
    }
  }
}
