using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE.Interfaces;
using IMU.EPM.System.Data.Repositories;
using IMU.EPM.System.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class NotificationService : Contracts.INotificationService
  {
    private readonly IEpmRepositoryAsync<NewCommerNotification> _newCommerNotificationRepository;
    private readonly IEpmRepositoryAsync<Schedule> _scheduleRepository;
    private readonly IEpmRepositoryAsync<BE.ReviewPeriod> _periodRepository;
    private readonly IDrlRepositoryAsync<DrlEmployee> _employeeRepository;
    private readonly IUnitOfWorkEpmAsync _epmUnitOfWork;
    private readonly MailerService _mailerService;
    private readonly string _fromEmail;
    public NotificationService(IEpmRepositoryAsync<NewCommerNotification> newCommerNotificationRepository
      , IEpmRepositoryAsync<Schedule> scheduleRepository
      , IDrlRepositoryAsync<DrlEmployee> employeeRepository
      , IEpmRepositoryAsync<BE.ReviewPeriod> periodRepository
      , MailerService mailerService
      , IUnitOfWorkEpmAsync epmUnitOfWork)
    {
      _newCommerNotificationRepository = newCommerNotificationRepository;
      _scheduleRepository = scheduleRepository;
      _employeeRepository = employeeRepository;
      _periodRepository = periodRepository;
      _epmUnitOfWork = epmUnitOfWork;
      _mailerService = mailerService;
      _fromEmail = ConfigurationManager.AppSettings["FromEmailAddress"];
    }

    public NewCommerNotificationDTO GetNewCommerNotification(int newCommerNotificationId)
    {
      NewCommerNotification notification = _newCommerNotificationRepository.Queryable().FirstOrDefault(n => n.NewCommerNotificationId == newCommerNotificationId && !n.Deleted);
      if (notification == null) throw new BusinessRuleViolation("Invalid notification.");

      var notificationDTO = new NewCommerNotificationDTO
      {
        NewCommerNotificationId = notification.NewCommerNotificationId,
        Notification = notification.Notification,
        ManagerServiceNumber = notification.ManagerServiceNumber,
        EmployeeServiceNumber = notification.EmployeeServiceNumber,
        Deleted = notification.Deleted,
        Relayed = notification.Relayed,
        ReviewPeriodId = notification.ReviewPeriodId,
        DateCreated = notification.DateCreated,
        RelayedToServiceNumber = notification.RelayedToServiceNumber,
        DateRelayed = notification.DateRelayed
      };
      DrlEmployee employee = _employeeRepository.GetByServiceNumber(notification.EmployeeServiceNumber);

      if (employee != null)
      {
        notificationDTO.EmployeeFullName = $"{Helper.ToPascalCase(employee.FirstName)} {Helper.ToPascalCase(employee.Surname)}";
      }

      return notificationDTO;
    }

    public NewCommerNotificationView GetNewCommerNotifications(string managerServiceNumber, int start, int numberOfRecords)
    {
      if (start < 0) start = 0;
      if (numberOfRecords < 1) numberOfRecords = 10;
      IQueryable<BE.NewCommerNotification> query = _newCommerNotificationRepository
        .Queryable()
        .Where(n => n.ManagerServiceNumber == managerServiceNumber && !n.Deleted);
      var view = new NewCommerNotificationView
      {
        TotalResults = query.Count()
      };
      view.Data = query.OrderByDescending(n => n.NewCommerNotificationId)
        .Skip(start).Take(numberOfRecords)
        .AsEnumerable()
        .Select(notification => new NewCommerNotificationDTO
        {
          NewCommerNotificationId = notification.NewCommerNotificationId,
          Notification = notification.Notification,
          ManagerServiceNumber = notification.ManagerServiceNumber,
          EmployeeServiceNumber = notification.EmployeeServiceNumber,
          Deleted = notification.Deleted,
          Relayed = notification.Relayed,
          ReviewPeriodId = notification.ReviewPeriodId,
          DateCreated = notification.DateCreated,
          RelayedToServiceNumber = notification.RelayedToServiceNumber,
          DateRelayed = notification.DateRelayed
        }).ToList();
      view.FilteredResults = view.Data.Count;
      foreach (NewCommerNotificationDTO notification in view.Data)
      {
        DrlEmployee employee = _employeeRepository.GetByServiceNumber(notification.EmployeeServiceNumber);
        if (employee != null)
        {
          notification.EmployeeFullName = $"{Helper.ToPascalCase(employee.FirstName)} {Helper.ToPascalCase(employee.Surname)}";
        }
      }
      return view;
    }

    public void DeleteNewCommerNotification(int newCommerNotificationId)
    {
      _newCommerNotificationRepository.Delete(newCommerNotificationId);
      _epmUnitOfWork.SaveChanges();
    }

    public async Task RelayNewCommerNotificationAsync(NewCommerNotificationDTO newCommerDto)
    {
      if (newCommerDto == null) throw new ArgumentNullException(nameof(newCommerDto));
      if (string.IsNullOrWhiteSpace(newCommerDto.RelayedToServiceNumber)) throw new ArgumentNullException();

      BE.NewCommerNotification newCommerNotification = _newCommerNotificationRepository.Queryable().FirstOrDefault(n => n.NewCommerNotificationId == newCommerDto.NewCommerNotificationId);
      if (newCommerNotification == null) throw new BusinessRuleViolation("Could not find notification to forward.");

      DrlEmployee employeeToTransferTo = _employeeRepository.GetByServiceNumber(newCommerDto.RelayedToServiceNumber);
      if (employeeToTransferTo == null) throw new BusinessRuleViolation("Could not find employee to forward notification to.");

      BE.ReviewPeriod period = _periodRepository.Queryable().FirstOrDefault(p => p.Active && p.ReviewPeriodId == newCommerNotification.ReviewPeriodId);
      if (period == null) throw new BusinessRuleViolation("Invalid financial year.");

      newCommerNotification.RelayedToServiceNumber = newCommerDto.RelayedToServiceNumber;
      newCommerNotification.Relayed = true;
      newCommerNotification.DateRelayed = DateTime.Now;
      newCommerNotification.Deleted = true;

      var notificationToTransfer = new NewCommerNotification
      {
        Notification = newCommerNotification.Notification,
        ManagerServiceNumber = newCommerDto.RelayedToServiceNumber,
        EmployeeServiceNumber = newCommerNotification.EmployeeServiceNumber,
        Deleted = false,
        Relayed = false,
        DateCreated = DateTime.Now,
        ReviewPeriodId = newCommerNotification.ReviewPeriodId
      };

      _newCommerNotificationRepository.Update(newCommerNotification);
      _newCommerNotificationRepository.Insert(notificationToTransfer);
      _epmUnitOfWork.SaveChanges();

      if (String.IsNullOrWhiteSpace(employeeToTransferTo.Email)) return;

      await ForwardNewcommerNotificationAsync(notificationToTransfer, period);
    }

    public IEnumerable<ScheduleDTO> GetMySchedule(string serviceNumber)
    {
      List<ScheduleDTO> meetings = _scheduleRepository
        .Queryable()
        .Where(s => s.ReviewPeriod.Active && !s.IsDeleted && (s.ServiceNumber == serviceNumber || s.ManagerServiceNumber == serviceNumber))
        .Select(s => new ScheduleDTO
        {
          ScheduleId = s.ScheduleId,
          ServiceNumber = s.ServiceNumber,
          ManagerServiceNumber = s.ManagerServiceNumber,
          ReviewPeriodId = s.ReviewPeriodId,
          Title = s.Title,
          Location = s.Location,
          Notification = s.Notification,
          DateFrom = s.DateFrom,
          DateTo = s.DateTo,
          DateScheduled = s.DateScheduled,
          IsDeleted = s.IsDeleted
        })
        .ToList();
      meetings.ForEach(meeting =>
      {
        List<DrlEmployee> drlEmployees = _employeeRepository.GetByEmployeeAndManager(meeting.ServiceNumber, meeting.ManagerServiceNumber).ToList();
        DrlEmployee employee = drlEmployees.FirstOrDefault(e => e.ServiceNumber == meeting.ServiceNumber);
        if (employee != null) meeting.EmployeeFullName = Helper.ToPascalCase(employee.FirstName) + " " + Helper.ToPascalCase(employee.Surname);
        DrlEmployee manager = drlEmployees.FirstOrDefault(e => e.ServiceNumber == meeting.ManagerServiceNumber);
        if (manager != null) meeting.ManagerFullName = Helper.ToPascalCase(manager.FirstName) + " " + Helper.ToPascalCase(manager.Surname);
      });
      return meetings;
    }

    public async Task ScheduleMeetingAsync(ScheduleDTO scheduleDTO)
    {
      if (scheduleDTO == null) throw new ArgumentNullException(nameof(scheduleDTO));
      BE.ReviewPeriod activePeriod = _periodRepository.GetActiveReviewPeriod();
      if (activePeriod == null) throw new BusinessRuleViolation("Financial year is closed.");
      var schedule = new Schedule
      {
        ScheduleId = scheduleDTO.ScheduleId,
        ServiceNumber = scheduleDTO.ServiceNumber,
        ManagerServiceNumber = scheduleDTO.ManagerServiceNumber,
        ReviewPeriodId = activePeriod.ReviewPeriodId,
        Title = scheduleDTO.Title,
        Location = scheduleDTO.Location,
        Notification = scheduleDTO.Notification,
        DateFrom = scheduleDTO.DateFrom,
        DateTo = scheduleDTO.DateTo,
        DateScheduled = scheduleDTO.ScheduleId == 0 ? DateTime.Now : scheduleDTO.DateScheduled,
        IsDeleted = scheduleDTO.IsDeleted
      };
      if (!schedule.IsValid) throw new BusinessRuleViolation(schedule.Errors);

      DrlEmployee envitee = _employeeRepository.GetByServiceNumber(schedule.ServiceNumber);
      if (envitee == null) throw new BusinessRuleViolation("Meeting could not be saved. The invited employee could not be found.");
      if (!_mailerService.ValidEmail(envitee.Email)) throw new BusinessRuleViolation("Meeting could not be saved. The employee invited does not have a valid email address.");

      IEnumerable<Schedule> managerClashes = _scheduleRepository.GetClashingMeetings(schedule.ManagerServiceNumber, schedule.DateFrom, schedule.DateTo, schedule.ScheduleId);
      if (managerClashes.Any()) throw new BusinessRuleViolation("You have clashing meetings.");

      IEnumerable<Schedule> employeClashes = _scheduleRepository.GetClashingMeetings(schedule.ServiceNumber, schedule.DateFrom, schedule.DateTo, schedule.ScheduleId);
      if (employeClashes.Any()) throw new BusinessRuleViolation("The invitee has clashing meetings.");

      if (schedule.ScheduleId > 0)
      {
        BE.Schedule scheduleToUpdate = _scheduleRepository.Find(schedule.ScheduleId);
        if (scheduleToUpdate == null) throw new BusinessRuleViolation("Invalid meeting.");
        if (scheduleToUpdate.DateFrom < DateTime.Now) throw new BusinessRuleViolation("You are not allowed to update a meeting that has already started");
        if (String.Compare(schedule.ServiceNumber, scheduleToUpdate.ServiceNumber) != 0)
        {
          schedule.ScheduleId = 0;
          scheduleToUpdate.IsDeleted = true;
          _scheduleRepository.Update(scheduleToUpdate);
          _scheduleRepository.Insert(schedule);
          await _epmUnitOfWork.SaveChangesAsync();
          await SendMeetingCancellationAsync(scheduleToUpdate, activePeriod);
          await SendMeetingRequestAsync(schedule);
        }
        else
        {
          scheduleToUpdate.Title = schedule.Title;
          scheduleToUpdate.Location = schedule.Location;
          scheduleToUpdate.Notification = schedule.Notification;
          scheduleToUpdate.DateFrom = schedule.DateFrom;
          scheduleToUpdate.DateTo = schedule.DateTo;
          scheduleToUpdate.ObjectState = Repository.Pattern.Infrastructure.ObjectState.Modified;
          await SendMeetingRequestAsync(scheduleToUpdate);
          await _epmUnitOfWork.SaveChangesAsync();
        }

      }
      else
      {
        _scheduleRepository.Insert(schedule);
        await _epmUnitOfWork.SaveChangesAsync();
        await SendMeetingRequestAsync(schedule);
      }

    }

    public async Task DeleteMeetingSchedule(int scheduleId)
    {
      Schedule schedule = _scheduleRepository.Include(s => s.ReviewPeriod).FirstOrDefault(s => s.ScheduleId == scheduleId);
      if (schedule == null) return;
      _scheduleRepository.Delete(schedule);
      await _epmUnitOfWork.SaveChangesAsync();
      var schedulePeriod = _periodRepository.Queryable().FirstOrDefault(p => p.ReviewPeriodId == schedule.ReviewPeriodId);
      if(schedulePeriod != null) await SendMeetingCancellationAsync(schedule, schedulePeriod);
    }

    private async Task ForwardNewcommerNotificationAsync(NewCommerNotification notification, BE.ReviewPeriod activePeriod)
    {
      DrlEmployee employee = _employeeRepository.GetByServiceNumber(notification.EmployeeServiceNumber);
      if (employee == null) throw new BusinessRuleViolation("Notification email could not be sent. Employee could not be found.");
      if (!_mailerService.ValidEmail(employee.Email)) throw new BusinessRuleViolation("Notification email could not be sent. Employee does not have a valid email address.");

      DrlEmployee manager = _employeeRepository.GetByServiceNumber(notification.ManagerServiceNumber);
      if (manager == null) throw new BusinessRuleViolation("Notification email could not be sent. Manager could not be found.");
      if (!_mailerService.ValidEmail(manager.Email)) throw new BusinessRuleViolation("Notification email could not be sent. Manager does not have a valid email address.");

      var mailDto = new MailDto
      {
        Email = new Email
        {
          To = new string[] { manager.Email },
          From = _fromEmail,
          Subject = String.Format(NotificationMessage.PlanCreationNewCommerEmailSubject, activePeriod.Period),
          Body = String.Format(NotificationMessage.PlanCreationNewCommerEmailBody,
              Helper.ToPascalCase(manager.FirstName),
              Helper.ToPascalCase(manager.Surname),
              Helper.ToPascalCase(employee.FirstName),
              Helper.ToPascalCase(employee.Surname)
              )
        }
      };

      await _mailerService.SendAsync(mailDto);
    }

    private async Task SendMeetingRequestAsync(Schedule schedule)
    {
      DrlEmployee envitee = _employeeRepository.GetByServiceNumber(schedule.ServiceNumber);
      if (envitee == null) throw new BusinessRuleViolation("Meeting request email could not be sent. The invited employee could not be found.");
      if (!_mailerService.ValidEmail(envitee.Email)) throw new BusinessRuleViolation("Meeting request email could not be sent. The employee invited does not have a valid email address.");

      DrlEmployee organizer = _employeeRepository.GetByServiceNumber(schedule.ManagerServiceNumber);
      if (organizer == null) throw new BusinessRuleViolation("Meeting request email could not be sent. The meeting organizer could not be found.");
      if (!_mailerService.ValidEmail(organizer.Email)) throw new BusinessRuleViolation("Meeting request email could not be sent. The meeting organizer does not have a valid email address.");

      BE.Attachment calendar = CreateVCard(schedule.Title, schedule.Location, $"{organizer.FirstName} {organizer.Surname}", organizer.Email, schedule.DateFrom, schedule.DateTo);
      string pmLink = ConfigurationManager.AppSettings["FurtherReadingLink"];

      var mailDto = new MailDto
      {
        Email = new Email
        {
          Attachments = new List<BE.Attachment> { calendar },
          To = new string[] { envitee.Email },
          From = organizer.Email,
          Subject = schedule.Title,
          Body = String.Format(NotificationMessage.NewMeetingBody
          , Helper.ToPascalCase(envitee.FirstName)
          , Helper.ToPascalCase(envitee.Surname)
          , schedule.Notification
          , pmLink
          , Helper.ToPascalCase(organizer.FirstName)
          , Helper.ToPascalCase(organizer.Surname))
        }
      };

      await _mailerService.SendAsync(mailDto);
    }

    public byte[] GetVCard(int scheduleId)
    {
      BE.Schedule schedule = _scheduleRepository.Queryable().FirstOrDefault(s => s.ScheduleId == scheduleId && !s.IsDeleted);
      if (schedule == null) throw new BusinessRuleViolation("Meeting schedule not found.");
      DrlEmployee organizer = _employeeRepository.GetByServiceNumber(schedule.ManagerServiceNumber);
      if (organizer == null) throw new BusinessRuleViolation("The meeting organizer could not be found.");

      BE.Attachment calendar = CreateVCard(schedule.Title, schedule.Location, $"{organizer.FirstName} {organizer.Surname}", organizer.Email, schedule.DateFrom, schedule.DateTo);
      return calendar.File;
    }
    private async Task SendMeetingCancellationAsync(Schedule schedule, BE.ReviewPeriod activePeriod)
    {
      DrlEmployee envitee = _employeeRepository.GetByServiceNumber(schedule.ServiceNumber);
      if (envitee == null) throw new BusinessRuleViolation("Cancellation Email could not be sent. The invited employee could not be found.");
      if (!_mailerService.ValidEmail(envitee.Email)) throw new BusinessRuleViolation("Cancellation Email could not be sent. The employee invited does not have a valid email address.");

      DrlEmployee organizer = _employeeRepository.GetByServiceNumber(schedule.ManagerServiceNumber);
      if (organizer == null) throw new BusinessRuleViolation("Cancellation Email could not be sent. The meeting organizer could not be found.");
      if (!_mailerService.ValidEmail(organizer.Email)) throw new BusinessRuleViolation("Cancellation Email could not be sent. The meeting organizer does not have a valid email address.");

      var mailDto = new MailDto
      {
        Email = new Email
        {
          To = new string[] { envitee.Email },
          From = organizer.Email,
          Subject = String.Format(NotificationMessage.MeetingCanellationSubject, activePeriod.Period),
          Body = String.Format(NotificationMessage.MeetingCanellationBody
          , Helper.ToPascalCase(envitee.FirstName)
          , Helper.ToPascalCase(envitee.Surname)
          , schedule.Title
          , Helper.ToPascalCase(organizer.FirstName)
          , Helper.ToPascalCase(organizer.Surname))
        }
      };
      await _mailerService.SendAsync(mailDto);
    }

    private BE.Attachment CreateVCard(string title, string location, string organizerName, string organizerEmail, DateTime start, DateTime end)
    {
      var attachment = new BE.Attachment { FileName = "Meeting.vcs" };
      var card = new CalendarFile(title, location, organizerName, organizerEmail, start, end);
      using (var stream = new MemoryStream())
      {
        var writer = new StreamWriter(stream);
        writer.Write(card.ToString());
        writer.Flush();
        stream.Position = 0;
        attachment.File = stream.ToArray();
      }
      return attachment;
    }
  }
}
