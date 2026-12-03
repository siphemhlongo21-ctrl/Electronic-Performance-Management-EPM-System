using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE.Interfaces;
using IMU.EPM.System.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class AdministrationService : Contracts.IAdministrationService
  {
    private readonly IEpmRepositoryAsync<BE.ReviewPeriod> _periodRepository;
    private readonly IEpmRepositoryAsync<BE.Review> _reviewRepository;
    private readonly IEpmRepositoryAsync<BE.ReviewException> _reviewExceptionRepository;
    private readonly IEpmRepositoryAsync<BE.ReviewExceptionType> _reviewExceptionTypeRepository;
    private readonly IEpmRepositoryAsync<BE.EpmUser> _userRepository;
    private readonly IDrlRepositoryAsync<BE.Drl.DrlEmployee> _employeeRepository;
    private readonly IEpmRepositoryAsync<BE.EpmUserRole> _userRoleRepository;
    private readonly IUnitOfWorkEpmAsync _epmUnitOfWork;
    private readonly MailerService _mailerService;
    private readonly string _fromEmail;
    public AdministrationService(IEpmRepositoryAsync<BE.ReviewPeriod> periodRepository
      , IEpmRepositoryAsync<BE.Review> reviewRepository
      , IEpmRepositoryAsync<BE.ReviewException> reviewExceptionRepository
      , IEpmRepositoryAsync<BE.ReviewExceptionType> reviewExceptionTypeRepository
      , IEpmRepositoryAsync<BE.EpmUser> userRepository
      , IEpmRepositoryAsync<BE.EpmUserRole> userRoleRepository
      , IDrlRepositoryAsync<BE.Drl.DrlEmployee> employeeRepository
      , IUnitOfWorkEpmAsync epmUnitOfWork
      , MailerService mailerService)
    {
      _periodRepository = periodRepository;
      _reviewRepository = reviewRepository;
      _reviewExceptionRepository = reviewExceptionRepository;
      _reviewExceptionTypeRepository = reviewExceptionTypeRepository;
      _userRepository = userRepository;
      _userRoleRepository = userRoleRepository;
      _employeeRepository = employeeRepository;
      _epmUnitOfWork = epmUnitOfWork;
      _mailerService = mailerService;
      _fromEmail = ConfigurationManager.AppSettings["FromEmailAddress"];
    }

    public IEnumerable<DTO.ReviewExceptionType> GetExceptionTypes()
    {
      return _reviewExceptionTypeRepository
        .Queryable()
        .Select(t => new DTO.ReviewExceptionType
        {
          ReviewExceptionTypeId = (int) t.ReviewExceptionTypeId,
          Description = t.Description
        });
    }
    public void SavePeriod(DTO.ReviewPeriod period)
    {
      if (period == null) throw new ArgumentNullException(nameof(period));
      BE.ReviewPeriod reviewPeriod = _periodRepository.Queryable().FirstOrDefault(r => r.ReviewPeriodId == period.PeriodId);      
      if(reviewPeriod == null)
      {
        reviewPeriod = new BE.ReviewPeriod
        {
          ReviewPeriodId = period.PeriodId,
          Period = period.Period,
          PlanCreationStartDate = period.PlanCreationStartDate,
          PlanCreationEndDate = period.PlanCreationEndDate,
          MidTermReviewStartDate = period.MidTermReviewStartDate,
          MidTermReviewEndDate = period.MidTermReviewEndDate,
          FinalReviewStartDate = period.FinalReviewStartDate,
          FinalReviewEndDate = period.FinalReviewEndDate,
          AddedByServiceNumber = period.AddedByServiceNumber,
          DateAdded =  DateTime.Now,
          Active = period.Active
        };
      }
      else
      {
        reviewPeriod.PlanCreationStartDate = period.PlanCreationStartDate;
        reviewPeriod.PlanCreationEndDate = period.PlanCreationEndDate;
        reviewPeriod.MidTermReviewStartDate = period.MidTermReviewStartDate;
        reviewPeriod.MidTermReviewEndDate = period.MidTermReviewEndDate;
        reviewPeriod.FinalReviewStartDate = period.FinalReviewStartDate;
        reviewPeriod.FinalReviewEndDate = period.FinalReviewEndDate;
        reviewPeriod.AddedByServiceNumber = period.AddedByServiceNumber;
        reviewPeriod.Active = period.Active;
      }
      if (!reviewPeriod.IsValid) throw new BusinessRuleViolation(reviewPeriod.Errors);
      if (reviewPeriod.ReviewPeriodId == 0)
      {
        if (_periodRepository.Queryable().Any(x => x.Period == reviewPeriod.Period)) throw new BusinessRuleViolation("The selected financial year is already on the system.");
        reviewPeriod.PlanCreationEndDate = reviewPeriod.PlanCreationEndDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        reviewPeriod.MidTermReviewEndDate = reviewPeriod.MidTermReviewEndDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        reviewPeriod.FinalReviewEndDate = reviewPeriod.FinalReviewEndDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        _periodRepository.Insert(reviewPeriod);
      }
      else
      {
        if (_periodRepository.Queryable().Any(x => x.Period == reviewPeriod.Period && x.ReviewPeriodId != reviewPeriod.ReviewPeriodId)) throw new BusinessRuleViolation("The selected financial year is already on the system.");
        reviewPeriod.PlanCreationEndDate = reviewPeriod.PlanCreationEndDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        reviewPeriod.MidTermReviewEndDate = reviewPeriod.MidTermReviewEndDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        reviewPeriod.FinalReviewEndDate = reviewPeriod.FinalReviewEndDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        _periodRepository.Update(reviewPeriod);
      }
      _epmUnitOfWork.SaveChanges();
    }

    public async Task SaveExceptionAsync(DTO.ReviewException exception)
    {
      if (exception == null) throw new ArgumentNullException(nameof(exception));
      if (!Enum.IsDefined(typeof(ReviewExceptionTypeEnum), exception.ReviewExceptionTypeId)) throw new BusinessRuleViolation("Invalid review exception.");
      if (exception.ExceptionEndDate == default(DateTime)) throw new BusinessRuleViolation("End date is require.");
      exception.ExceptionEndDate = exception.ExceptionEndDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
      var reviewException = new BE.ReviewException
      {
        ExceptionServiceNumber = exception.ExceptionServiceNumber,
        AddedByServiceNumber = exception.AddedByServiceNumber,
        DateAdded = DateTime.Now,
        ExceptionStartDate = exception.ExceptionStartDate,
        ExceptionEndDate = exception.ExceptionEndDate,
        ReviewPeriodId = exception.ReviewPeriodId,
        ReviewExceptionTypeId = (ReviewExceptionTypeEnum)exception.ReviewExceptionTypeId,
        IsDeleted = false
      };
      if (!reviewException.IsValid) throw new BusinessRuleViolation(reviewException.Errors);      
      BE.EpmUser user = _userRepository.GetUser(reviewException.AddedByServiceNumber);
      if (user == null) throw new BusinessRuleViolation("You are not authorized.");
      IEnumerable<BE.EpmUserRole> userRoles = _userRoleRepository.GetUserRoles(user.UserId);
      if (!userRoles.Any(r => r.EpmRoleId == EpmRoleEnum.Admin)) throw new BusinessRuleViolation("You are not authorized.");
      IEnumerable<BE.ReviewException> clashingExceptions = _reviewExceptionRepository
        .Queryable()
        .Where(e => e.ExceptionServiceNumber == reviewException.ExceptionServiceNumber && !e.IsDeleted && reviewException.ExceptionStartDate <= e.ExceptionEndDate && e.ExceptionStartDate <= reviewException.ExceptionEndDate && e.ReviewPeriodId == reviewException.ReviewPeriodId && e.ReviewExceptionTypeId == (ReviewExceptionTypeEnum)reviewException.ReviewExceptionTypeId);
      if (clashingExceptions.Any()) throw new BusinessRuleViolation("This exception clashes with another that has been previously added for the employee.");
      DrlEmployee employee = _employeeRepository.GetByServiceNumber(reviewException.ExceptionServiceNumber);
      if (employee == null) throw new BusinessRuleViolation("Invalid employee.");
      _reviewExceptionRepository.Insert(reviewException);
      await _epmUnitOfWork.SaveChangesAsync();
    }
       
    public async Task DeleteExceptionAsync(DTO.ReviewException exception)
    {
      BE.ReviewException reviewException = _reviewExceptionRepository
        .Queryable()
        .FirstOrDefault(e => !e.IsDeleted && e.ReviewExceptionId == exception.ReviewExceptionId);

      if (reviewException != null)
      {
        reviewException.IsDeleted = true;
        _reviewExceptionRepository.Update(reviewException);
        await _epmUnitOfWork.SaveChangesAsync();
      }
    }
    public DTO.ReviewExceptionView GetExceptions(int start, int numberOfRecords)
    {
      if (start < 0) start = 0;
      if (numberOfRecords <= 0) numberOfRecords = 10;
      var today = DateTime.Today;
      IQueryable<BE.ReviewException> query = _reviewExceptionRepository
        .Queryable()
        .Where(e => (e.ExceptionStartDate >= today || e.ExceptionStartDate <= today && e.ExceptionEndDate >= today) && !e.IsDeleted)
        .OrderBy(e => e.ExceptionStartDate);

      var view = new DTO.ReviewExceptionView
      {
        TotalResults = query.Count()
      };
      IEnumerable<BE.ReviewException> reviewExceptions = query.Skip(start).Take(numberOfRecords).AsEnumerable();
      List<DTO.ReviewException> exceptions = new List<DTO.ReviewException>();
      foreach (var reviewException in reviewExceptions)
      {
        List<DrlEmployee> employees = _employeeRepository.GetByServiceNumber(new List<string> { reviewException.ExceptionServiceNumber, reviewException.AddedByServiceNumber }).ToList();
        DrlEmployee exceptionEmployee = employees.FirstOrDefault(e => e.ServiceNumber == reviewException.ExceptionServiceNumber);
        DrlEmployee adminEmployee = employees.FirstOrDefault(e => e.ServiceNumber == reviewException.AddedByServiceNumber);
        BE.ReviewPeriod period = _periodRepository.Find(reviewException.ReviewPeriodId);
        exceptions.Add(new DTO.ReviewException
        {
          ReviewExceptionId = reviewException.ReviewExceptionId,
          ExceptionServiceNumber = reviewException.ExceptionServiceNumber,
          FullNameExceptionEmployee = $"{exceptionEmployee?.FirstName} {exceptionEmployee?.Surname}",
          AddedByServiceNumber = reviewException.AddedByServiceNumber,
          FullNameAddedByPerson = $"{adminEmployee?.FirstName} {adminEmployee?.Surname}",
          DateAdded = reviewException.DateAdded,
          ExceptionStartDate = reviewException.ExceptionStartDate,
          ExceptionEndDate = reviewException.ExceptionEndDate,
          ReviewPeriodId = reviewException.ReviewPeriodId,
          Period = period?.Period,
          ReviewExceptionTypeId = (int)reviewException.ReviewExceptionTypeId
        });
      }
      view.Data = exceptions;
      view.FilteredResults = exceptions.Count;
      return view;
    }
  }
}
