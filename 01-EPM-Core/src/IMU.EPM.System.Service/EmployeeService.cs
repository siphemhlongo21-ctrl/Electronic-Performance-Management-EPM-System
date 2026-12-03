using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Data.Repositories;
using IMU.EPM.System.Service.Contracts;
using System.Configuration;

namespace IMU.EPM.System.Service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IDrlRepositoryAsync<DrlEmployee> _drlEmployeeRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewDelegation> _delegationRepository;
        private readonly IEpmRepositoryAsync<BE.Review> _reviewRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewPeriod> _periodRepository;
        private readonly IUnitOfWorkEpmAsync _epmUnitOfWork;
        private readonly MailerService _mailerService;
        public EmployeeService(IDrlRepositoryAsync<DrlEmployee> drlEmployeeRepository
          , IEpmRepositoryAsync<BE.ReviewDelegation> delegationRepository
          , IEpmRepositoryAsync<BE.Review> reviewRepository
          , IEpmRepositoryAsync<BE.ReviewPeriod> periodRepository
          , IUnitOfWorkEpmAsync epmUnitOfWork
          , MailerService mailerService)
        {
            _drlEmployeeRepository = drlEmployeeRepository;
            _delegationRepository = delegationRepository;
            _reviewRepository = reviewRepository;
            _periodRepository = periodRepository;
            _epmUnitOfWork = epmUnitOfWork;
            _mailerService = mailerService;
        }

        public IEnumerable<Employee> GetDirectReports(string serviceNumber)
        {
            return _drlEmployeeRepository.GetDirectReports(serviceNumber).AsEnumerable().Select(employee => new Employee
            {
                ServiceNumber = employee.ServiceNumber,
                FirstName = Helper.ToPascalCase(employee.FirstName),
                Surname = Helper.ToPascalCase(employee.Surname),
                Designation = employee.Designation,
                Department = employee.Department,
                TaskGrade = employee.TaskGrade,
                ManagerServiceNumber = employee.ManagerServiceNumber,
                Email = Helper.ValidEmail(employee.Email) ? employee.Email : null,
                DateEngaged = employee.DateEngaged,
                IsManager = employee.IsManager.HasValue ? employee.IsManager.Value : false,
                IsActive = String.Compare(employee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                RequiresCoachingReport = RequiresCoachingReport(employee.TaskGrade)
            }).ToList();
        }

        public IEnumerable<Employee> GetDelegatedEmployees(string serviceNumber, int reviewDelegationTypeId)
        {
            if (!Enum.IsDefined(typeof(BE.ReviewDelegationTypeEnum), reviewDelegationTypeId)) throw new BusinessRuleViolation("Invalid delegation.");
            IEnumerable<string> delegators = _delegationRepository.GetMyDelegators(serviceNumber, (BE.ReviewDelegationTypeEnum)reviewDelegationTypeId).Select(d => d.ManagerServiceNumber).ToList();


            return _drlEmployeeRepository.Queryable().Where(e => delegators.Contains(e.ServiceNumber)).AsEnumerable().Select(employee => new Employee
            {
                ServiceNumber = employee.ServiceNumber,
                FirstName = Helper.ToPascalCase(employee.FirstName),
                Surname = Helper.ToPascalCase(employee.Surname),
                Designation = employee.Designation,
                Department = employee.Department,
                TaskGrade = employee.TaskGrade,
                ManagerServiceNumber = employee.ManagerServiceNumber,
                Email = Helper.ValidEmail(employee.Email) ? employee.Email : null,
                DateEngaged = employee.DateEngaged,
                IsManager = employee.IsManager.HasValue ? employee.IsManager.Value : false,
                IsActive = String.Compare(employee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                RequiresCoachingReport = RequiresCoachingReport(employee.TaskGrade)
            }).ToList();
        }

        public IEnumerable<Employee> GetReviewEmployees(string serviceNumber, ReviewTypeEnum reviewType, int periodId)
        {
            if (reviewType == ReviewTypeEnum.Moderation)
            {
                return GetEmployeesForModeration(serviceNumber, periodId);
            }

            List<string> reviewers = new List<string> { serviceNumber };

            BE.ReviewDelegationTypeEnum reviewDelegationType = BE.ReviewDelegationTypeEnum.Midterm;
            if (reviewType == ReviewTypeEnum.FinalReview) reviewDelegationType = BE.ReviewDelegationTypeEnum.Final;
            List<string> delegatorsServiceNumbers = _delegationRepository.GetMyDelegators(serviceNumber, reviewDelegationType).Select(d => d.AddedByServiceNumber).ToList();

            reviewers.AddRange(delegatorsServiceNumbers);

            IQueryable<string> serviceNumbersWithReviewsQuery = null;

            switch (reviewType)
            {
                case ReviewTypeEnum.MidtermReview:
                    serviceNumbersWithReviewsQuery = _reviewRepository
                      .Queryable()
                      .Where(r => r.IsLocked == false && r.ReviewStatusId > BE.ReviewStatusEnum.Pendingapproval && r.ReviewPeriodId == periodId && reviewers.Contains(r.ManagerServiceNumber))
                      .Select(r => r.ServiceNumber);
                    break;
                case ReviewTypeEnum.FinalReview:
                    serviceNumbersWithReviewsQuery = _reviewRepository
                      .Queryable()
                      .Where(r => r.IsLocked == false && r.ReviewStatusId > BE.ReviewStatusEnum.Pendingmidtermsignature && r.ReviewPeriodId == periodId && reviewers.Contains(r.ManagerServiceNumber))
                      .Select(r => r.ServiceNumber);
                    break;
            }

            var serviceNumbersWithReview = serviceNumbersWithReviewsQuery.ToList();

            return _drlEmployeeRepository.Queryable().Where(e => serviceNumbersWithReview.Contains(e.ServiceNumber)).OrderBy(e => e.FirstName).AsEnumerable().Select(drlEmployee => new Employee
            {
                ServiceNumber = drlEmployee.ServiceNumber,
                FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                Surname = Helper.ToPascalCase(drlEmployee.Surname),
                Designation = drlEmployee.Designation,
                Department = drlEmployee.Department,
                TaskGrade = drlEmployee.TaskGrade,
                ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                DateEngaged = drlEmployee.DateEngaged,
                IsManager = drlEmployee.IsManager ?? false,
                IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
            }).ToList();
        }

        public IEnumerable<Employee> GetReviewEmployees(string managerServiceNumber, int periodId)
        {
            DrlEmployee employee = _drlEmployeeRepository.Queryable().FirstOrDefault(e => e.ServiceNumber == managerServiceNumber);
            if (employee == null) throw new BusinessRuleViolation("Could not find manager details.");
            List<string> reviewers = new List<string>();
            if (employee.IsManager.HasValue && employee.IsManager.Value == true) reviewers.Add(managerServiceNumber);
            List<string> delegatorsServiceNumbers = _delegationRepository.GetMyDelegators(managerServiceNumber, BE.ReviewDelegationTypeEnum.Assignplan).Select(d => d.AddedByServiceNumber).ToList();
            reviewers.AddRange(delegatorsServiceNumbers);
            reviewers = reviewers.Select(r => r).Distinct().ToList();
            List<string> serviceNumbersWithReview = _reviewRepository
                  .Queryable()
                  .Where(r => r.IsLocked == false && r.ReviewPeriodId == periodId && reviewers.Contains(r.ManagerServiceNumber))
                  .Select(r => r.ServiceNumber)
                  .Distinct()
                  .ToList();
            return _drlEmployeeRepository.Queryable().Where(e => serviceNumbersWithReview.Contains(e.ServiceNumber)).OrderBy(e => e.FirstName).AsEnumerable().Select(drlEmployee => new Employee
            {
                ServiceNumber = drlEmployee.ServiceNumber,
                FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                Surname = Helper.ToPascalCase(drlEmployee.Surname),
                Designation = drlEmployee.Designation,
                Department = drlEmployee.Department,
                TaskGrade = drlEmployee.TaskGrade,
                ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                DateEngaged = drlEmployee.DateEngaged,
                IsManager = drlEmployee.IsManager ?? false,
                IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
            })
            .ToList();
        }
        public DTO.PagedEmployee GetEmployeesWithoutPlans(DirectReportPlansRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.ServiceNumber)) throw new BusinessRuleViolation("The service number of the manager requesting employee without plans is required.");
            List<string> reviewers = new List<string> { request.ServiceNumber };
            List<string> delegatorsServiceNumbers = _delegationRepository.GetMyDelegators(request.ServiceNumber).Select(d => d.AddedByServiceNumber).ToList();
            reviewers.AddRange(delegatorsServiceNumbers);
            List<Employee> employees = _drlEmployeeRepository.Queryable().Where(e => reviewers.Contains(e.ManagerServiceNumber) && string.Compare(e.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0).OrderBy(e => e.FirstName).AsEnumerable().Select(drlEmployee => new Employee
            {
                ServiceNumber = drlEmployee.ServiceNumber,
                FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                Surname = Helper.ToPascalCase(drlEmployee.Surname),
                Designation = drlEmployee.Designation,
                Department = drlEmployee.Department,
                TaskGrade = drlEmployee.TaskGrade,
                ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                DateEngaged = drlEmployee.DateEngaged,
                IsManager = drlEmployee.IsManager ?? false,
                IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
            }).ToList();
            List<string> allMyEmployeeServiceNumbers = employees.Select(e => e.ServiceNumber).ToList();
            List<string> serviceNumbersWithReview = _reviewRepository
                  .Queryable()
                  .Where(r => r.IsLocked == false && r.ReviewPeriodId == request.PeriodId && allMyEmployeeServiceNumbers.Contains(r.ServiceNumber))
                  .Select(r => r.ServiceNumber)
                  .ToList();
            IEnumerable<Employee> query = employees.Where(e => !serviceNumbersWithReview.Contains(e.ServiceNumber)).OrderBy(e => e.FirstName);
            var view = new PagedEmployee
            {
                TotalResults = query.Count(),
                Data = query.Skip(request.Start).Take(request.NumberOfRecords).ToList()
            };
            view.FilteredResults = view.Data.Count;
            return view;
        }

        public IEnumerable<DTO.Employee> GetEmployeesToTransferPlansTo(string managerServiceNumber, int reviewPeriodId)
        {
            if (String.IsNullOrWhiteSpace(managerServiceNumber)) throw new BusinessRuleViolation("The service number of the manager requesting employee without plans is required.");

            List<Employee> employees = _drlEmployeeRepository.Queryable().Where(e => e.ManagerServiceNumber == managerServiceNumber && String.Compare(e.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0).OrderBy(e => e.FirstName).AsEnumerable().Select(drlEmployee => new Employee
            {
                ServiceNumber = drlEmployee.ServiceNumber,
                FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                Surname = Helper.ToPascalCase(drlEmployee.Surname),
                Designation = drlEmployee.Designation,
                Department = drlEmployee.Department,
                TaskGrade = drlEmployee.TaskGrade,
                ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                DateEngaged = drlEmployee.DateEngaged,
                IsManager = drlEmployee.IsManager ?? false,
                IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
            }).ToList();

            List<string> allMyEmployeeServiceNumbers = employees.Select(e => e.ServiceNumber).ToList();

            List<BE.Review> reviews = _reviewRepository
                  .Queryable()
                  .Where(r => r.IsLocked == false && r.ReviewPeriodId == reviewPeriodId && r.ReviewPeriod.Active && allMyEmployeeServiceNumbers.Contains(r.ServiceNumber))
                  .ToList();

            List<string> serviceNumbersWithReview = reviews.Select(r => r.ServiceNumber).ToList();

            List<Employee> employeesWithoutPlans = employees.Where(e => !serviceNumbersWithReview.Contains(e.ServiceNumber)).OrderBy(e => e.FirstName).AsEnumerable().Select(e => e).ToList();


            return employeesWithoutPlans;

        }

        public DTO.PagedEmployee GetEmployeesPendingModeration(DirectReportPlansRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.ServiceNumber)) throw new BusinessRuleViolation("The service number of the moderator requesting employee without plans is required.");
            List<string> serviceNumbersPendingModeration = _reviewRepository.Include(r => r.ReviewPeriod)
              .Where(r => r.ModeratorServiceNumber == request.ServiceNumber && r.ReviewPeriod.ReviewPeriodId == request.PeriodId && r.ReviewStatusId == BE.ReviewStatusEnum.Pendingmoderation && !r.IsLocked)
              .Select(r => r.ServiceNumber).ToList();
            IQueryable<DrlEmployee> query = _drlEmployeeRepository.Queryable().Where(e => serviceNumbersPendingModeration.Contains(e.ServiceNumber)).OrderBy(e => e.FirstName);
            var view = new PagedEmployee
            {
                TotalResults = query.Count()
            };
            view.Data = query.Skip(request.Start).Take(request.NumberOfRecords)
            .AsEnumerable()
            .Select(drlEmployee => new Employee
            {
                ServiceNumber = drlEmployee.ServiceNumber,
                FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                Surname = Helper.ToPascalCase(drlEmployee.Surname),
                Designation = drlEmployee.Designation,
                Department = drlEmployee.Department,
                TaskGrade = drlEmployee.TaskGrade,
                ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                DateEngaged = drlEmployee.DateEngaged,
                IsManager = drlEmployee.IsManager ?? false,
                IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
            }).ToList();
            view.FilteredResults = view.Data.Count;
            return view;
        }

        public Employee GetEmployee(string serviceNumber)
        {
            DrlEmployee drlEmployee = _drlEmployeeRepository.GetByServiceNumber(serviceNumber);

            if (drlEmployee == null) return null;

            return new Employee
            {
                ServiceNumber = drlEmployee.ServiceNumber,
                FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                Surname = Helper.ToPascalCase(drlEmployee.Surname),
                Designation = drlEmployee.Designation,
                Department = drlEmployee.Department,
                TaskGrade = drlEmployee.TaskGrade,
                ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                DateEngaged = drlEmployee.DateEngaged,
                IsManager = drlEmployee.IsManager ?? false,
                IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
            };
        }

        public IEnumerable<Employee> GetByFullName(string firstName, string surname)
        {
            return _drlEmployeeRepository.GetByFullName(firstName, surname).Select(drlEmployee => new Employee
            {
                ServiceNumber = drlEmployee.ServiceNumber,
                FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                Surname = Helper.ToPascalCase(drlEmployee.Surname),
                Designation = drlEmployee.Designation,
                Department = drlEmployee.Department,
                TaskGrade = drlEmployee.TaskGrade,
                ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                DateEngaged = drlEmployee.DateEngaged,
                IsManager = drlEmployee.IsManager ?? false,
                IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
            });
        }

        public async Task DelegateEmployeeAsync(DTO.ReviewDelegation delegation)
        {
            if (delegation == null) throw new ArgumentNullException(nameof(delegation));
            if (!Enum.IsDefined(typeof(BE.ReviewDelegationTypeEnum), delegation.ReviewDelegationTypeId)) throw new BusinessRuleViolation("Invalid delegation.");
            var today = DateTime.Today;
            BE.ReviewDelegation reviewDelegation = _delegationRepository.GetMyDelegations(delegation.ManagerServiceNumber, (BE.ReviewDelegationTypeEnum)delegation.ReviewDelegationTypeId).FirstOrDefault();
            if (reviewDelegation != null)
            {
                reviewDelegation.IsActive = delegation.IsActive;
                reviewDelegation.AddedByServiceNumber = delegation.AddedByServiceNumber;
                if (delegation.IsActive)
                {
                    reviewDelegation.StartDate = delegation.StartDate;
                    reviewDelegation.EndDate = GetEndDate(delegation.EndDate);
                    reviewDelegation.ReviewPeriodId = delegation.ReviewPeriodId;
                }
                reviewDelegation.LastUpdated = DateTime.Now;
            }
            else
            {
                reviewDelegation = new BE.ReviewDelegation
                {
                    IsActive = true,
                    AddedByServiceNumber = delegation.AddedByServiceNumber,
                    ManagerServiceNumber = delegation.ManagerServiceNumber,
                    DelegateeServiceNumber = delegation.DelegateeServiceNumber,
                    StartDate = delegation.StartDate,
                    EndDate = GetEndDate(delegation.EndDate),
                    ReviewPeriodId = delegation.ReviewPeriodId,
                    ReviewDelegationTypeId = (BE.ReviewDelegationTypeEnum)delegation.ReviewDelegationTypeId,
                    LastUpdated = DateTime.Now,
                    DateAdded = DateTime.Now
                };
            }
            if (!reviewDelegation.IsValid) throw new BusinessRuleViolation(reviewDelegation.Errors);
            BE.ReviewPeriod delegationPeriod = _periodRepository.Queryable().FirstOrDefault(x => x.Active && x.ReviewPeriodId == reviewDelegation.ReviewPeriodId);
            if (delegationPeriod == null) throw new BusinessRuleViolation("Invalid financial year. The financial year for delegation does not exist or has been closed.");
            if (!delegationPeriod.Active) throw new BusinessRuleViolation("The financial year for the delegation has been closed.");
            if (String.Compare(reviewDelegation.ManagerServiceNumber, reviewDelegation.DelegateeServiceNumber, StringComparison.InvariantCultureIgnoreCase) == 0) throw new BusinessRuleViolation("You cannot delegate to yourself.");
            IEnumerable<BE.ReviewDelegation> managerDelegations = _delegationRepository.GetMyDelegations(delegation.ManagerServiceNumber, (BE.ReviewDelegationTypeEnum)delegation.ReviewDelegationTypeId);
            if (managerDelegations.Any() && !managerDelegations.Any(x => x.DelegateeServiceNumber == reviewDelegation.DelegateeServiceNumber)) throw new BusinessRuleViolation("You are only allowed to delegate to only one person at a time.");
            DrlEmployee delegatee = _drlEmployeeRepository.GetByServiceNumber(reviewDelegation.DelegateeServiceNumber);
            if (delegatee == null) throw new BusinessRuleViolation("Delegatee could not be found.");
            DrlEmployee manager = _drlEmployeeRepository.GetByServiceNumber(reviewDelegation.ManagerServiceNumber);
            if (manager == null) throw new BusinessRuleViolation("Manager could not be found.");
            if (reviewDelegation.DelegationId == 0)
            {
                if (String.Compare(delegatee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) != 0) throw new BusinessRuleViolation("Delegatee has been terminated.");
                if (!Helper.ValidEmail(delegatee.Email)) throw new BusinessRuleViolation("Delegatee does not have an email.");
                _delegationRepository.Insert(reviewDelegation);
            }
            else
            {
                _delegationRepository.Update(reviewDelegation);
            }
            await _epmUnitOfWork.SaveChangesAsync();
        }

        private DateTime GetEndDate(DateTime endDate)
        {
            return endDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        }

        public async Task SendDelegationAlertEmailAsync(List<DTO.ReviewDelegation> delegations)
        {
            DrlEmployee delegatee = _drlEmployeeRepository.GetByServiceNumber(delegations.FirstOrDefault().DelegateeServiceNumber);
            if (delegatee == null) throw new BusinessRuleViolation("Email could not be sent because delegatee could not be found.");

            DrlEmployee manager = _drlEmployeeRepository.GetByServiceNumber(delegations.FirstOrDefault().ManagerServiceNumber);
            if (manager == null) throw new BusinessRuleViolation("Email could not be sent because manager could not be found.");
            var delegationDescriptions = new List<string>();
            foreach (var delegation in delegations)
            {
                var reviewDelegation = _delegationRepository.Include(x => x.ReviewDelegationType)
                .Where(x => x.ReviewDelegationTypeId == (BE.ReviewDelegationTypeEnum)delegation.ReviewDelegationTypeId)
                .Select(x => x.ReviewDelegationType.Description)
                .FirstOrDefault();
                if (!String.IsNullOrWhiteSpace(reviewDelegation)) delegationDescriptions.Add(reviewDelegation);
            }

            var descriptions = String.Join("</br>", delegationDescriptions);

            var emailDto = new MailDto
            {
                Email = new Email
                {
                    To = new[] { delegatee.Email },
                    From = manager.Email,
                    Subject = NotificationMessage.DelegationAlertSubject,
                    Body = String.Format(NotificationMessage.DelegationAlertBody
                , Helper.ToPascalCase(delegatee.FirstName)
                , Helper.ToPascalCase(delegatee.Surname)
                , descriptions
                , delegations.FirstOrDefault().StartDate.Date
                , delegations.FirstOrDefault().EndDate.Date
                , Helper.ToPascalCase(manager.FirstName)
                , Helper.ToPascalCase(manager.Surname))
                }
            };

            await _mailerService.SendAsync(emailDto);
        }

        public DTO.ReviewDelegation GetDelegation(string managerServiceNumber, int reviewDelegationTypeId)
        {
            if (!Enum.IsDefined(typeof(BE.ReviewDelegationTypeEnum), reviewDelegationTypeId)) throw new BusinessRuleViolation("Invalid delegation.");

            return _delegationRepository
              .Include(x => x.ReviewDelegationType)
              .OrderBy(d => d.DateAdded)
              .Where(d => d.ManagerServiceNumber == managerServiceNumber && d.ReviewDelegationTypeId == (BE.ReviewDelegationTypeEnum)reviewDelegationTypeId && d.IsActive && d.ReviewPeriod.Active)
              .Select(d => new DTO.ReviewDelegation
              {
                  DelegationId = d.DelegationId,
                  ManagerServiceNumber = d.ManagerServiceNumber,
                  DelegateeServiceNumber = d.DelegateeServiceNumber,
                  AddedByServiceNumber = d.AddedByServiceNumber,
                  StartDate = d.StartDate,
                  EndDate = d.EndDate,
                  IsActive = d.IsActive,
                  ReviewPeriodId = d.ReviewPeriodId,
                  Description = d.ReviewDelegationType.Description,
                  ReviewDelegationTypeId = (int)d.ReviewDelegationTypeId
              })
              .FirstOrDefault();
        }

        public DTO.ReviewDelegation GetCurrentDelegation(string managerServiceNumber, int reviewPeriodId, int reviewDelegationTypeId)
        {
            if (!Enum.IsDefined(typeof(BE.ReviewDelegationTypeEnum), reviewDelegationTypeId)) throw new BusinessRuleViolation("Invalid delegation.");
            DateTime now = DateTime.Now;
            return _delegationRepository
              .Include(x => x.ReviewDelegationType)
              .OrderBy(d => d.DateAdded)
              .Where(d => d.ManagerServiceNumber == managerServiceNumber && d.ReviewDelegationTypeId == (BE.ReviewDelegationTypeEnum)reviewDelegationTypeId && d.IsActive && d.ReviewPeriodId == reviewPeriodId && d.ReviewPeriod.Active && d.StartDate <= now && d.EndDate >= now)
              .Select(d => new DTO.ReviewDelegation
              {
                  DelegationId = d.DelegationId,
                  ManagerServiceNumber = d.ManagerServiceNumber,
                  DelegateeServiceNumber = d.DelegateeServiceNumber,
                  AddedByServiceNumber = d.AddedByServiceNumber,
                  StartDate = d.StartDate,
                  EndDate = d.EndDate,
                  IsActive = d.IsActive,
                  ReviewPeriodId = d.ReviewPeriodId,
                  Description = d.ReviewDelegationType.Description,
                  ReviewDelegationTypeId = (int)d.ReviewDelegationTypeId
              })
              .FirstOrDefault();
        }

        public List<DTO.ReviewDelegation> GetDelegations(string managerServiceNumber)
        {
            return _delegationRepository
              .Include(x => x.ReviewDelegationType)
              .OrderBy(d => d.DateAdded)
              .Where(d => d.ManagerServiceNumber == managerServiceNumber && d.IsActive && d.ReviewPeriod.Active)
              .Select(d => new DTO.ReviewDelegation
              {
                  DelegationId = d.DelegationId,
                  ManagerServiceNumber = d.ManagerServiceNumber,
                  DelegateeServiceNumber = d.DelegateeServiceNumber,
                  AddedByServiceNumber = d.AddedByServiceNumber,
                  StartDate = d.StartDate,
                  EndDate = d.EndDate,
                  IsActive = d.IsActive,
                  ReviewPeriodId = d.ReviewPeriodId,
                  Description = d.ReviewDelegationType.Description,
                  ReviewDelegationTypeId = (int)d.ReviewDelegationTypeId
              })
              .ToList();
        }

        public IEnumerable<DTO.Employee> GetMyDelegators(string serviceNumber, int reviewDelegationTypeId)
        {
            if (!Enum.IsDefined(typeof(BE.ReviewDelegationTypeEnum), reviewDelegationTypeId)) throw new BusinessRuleViolation("Invalid delegation.");

            List<string> delegators = _delegationRepository.GetMyDelegators(serviceNumber, (BE.ReviewDelegationTypeEnum)reviewDelegationTypeId)
              .Select(s => s.ManagerServiceNumber)
              .Distinct()
              .ToList();

            return _drlEmployeeRepository.GetByServiceNumber(delegators)
              .ToList()
              .Select(drlEmployee => new Employee
              {
                  ServiceNumber = drlEmployee.ServiceNumber,
                  FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                  Surname = Helper.ToPascalCase(drlEmployee.Surname),
                  Designation = drlEmployee.Designation,
                  Department = drlEmployee.Department,
                  TaskGrade = drlEmployee.TaskGrade,
                  ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                  Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                  DateEngaged = drlEmployee.DateEngaged,
                  IsManager = drlEmployee.IsManager ?? false,
                  IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                  RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
              });
        }

        public IEnumerable<DTO.Employee> GetMyDelegators(string serviceNumber)
        {
            List<string> delegators = _delegationRepository.GetMyDelegators(serviceNumber)
              .Select(s => s.ManagerServiceNumber)
              .Distinct()
              .ToList();
            return _drlEmployeeRepository.GetByServiceNumber(delegators)
              .ToList()
              .Select(drlEmployee => new Employee
              {
                  ServiceNumber = drlEmployee.ServiceNumber,
                  FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                  Surname = Helper.ToPascalCase(drlEmployee.Surname),
                  Designation = drlEmployee.Designation,
                  Department = drlEmployee.Department,
                  TaskGrade = drlEmployee.TaskGrade,
                  ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                  Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                  DateEngaged = drlEmployee.DateEngaged,
                  IsManager = drlEmployee.IsManager ?? false,
                  IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                  RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
              });
        }

        public void DeleteDelegation(string managerServiceNumber)
        {
            IEnumerable<BE.ReviewDelegation> delegations = _delegationRepository.Queryable().Where(d => d.ManagerServiceNumber == managerServiceNumber);

            if (!delegations.Any()) return;

            foreach (BE.ReviewDelegation delegation in delegations)
            {
                delegation.IsActive = false;
                delegation.LastUpdated = DateTime.Now;
                _delegationRepository.Update(delegation);
            }

            _epmUnitOfWork.SaveChanges();
        }

        public IEnumerable<Employee> GetEmployeesForModeration(string moderatorServiceNumber, int periodId)
        {
            List<string> moderationServiceNumbers = _reviewRepository
              .Include(r => r.ReviewPeriod)
              .Where(r => r.IsLocked == false && r.ReviewStatusId > BE.ReviewStatusEnum.Pendingfinalsignature && r.ReviewStatusId <= BE.ReviewStatusEnum.Pendingmanagermoderationsignature && r.ReviewPeriodId == periodId && r.ModeratorServiceNumber == moderatorServiceNumber)
              .Select(x => x.ServiceNumber)
              .Distinct()
              .ToList();

            return _drlEmployeeRepository
              .Queryable()
              .Where(e => moderationServiceNumbers.Contains(e.ServiceNumber))
              .OrderBy(e => e.FirstName)
              .AsEnumerable()
              .Select(drlEmployee => new Employee
              {
                  ServiceNumber = drlEmployee.ServiceNumber,
                  FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                  Surname = Helper.ToPascalCase(drlEmployee.Surname),
                  Designation = drlEmployee.Designation,
                  Department = drlEmployee.Department,
                  TaskGrade = drlEmployee.TaskGrade,
                  ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                  Email = Helper.ValidEmail(drlEmployee.Email) ? drlEmployee.Email : null,
                  DateEngaged = drlEmployee.DateEngaged,
                  IsManager = drlEmployee.IsManager ?? false,
                  IsActive = String.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false,
                  RequiresCoachingReport = RequiresCoachingReport(drlEmployee.TaskGrade)
              });
        }

        internal bool RequiresCoachingReport(string taskGrade)
        {
            string[] coachingReportTaskGrades = ConfigurationManager.AppSettings["CoachingReportGrades"].Split(',');
            if (coachingReportTaskGrades == null) return false;
            return coachingReportTaskGrades.Any(g => String.Compare(g.Trim(), taskGrade, StringComparison.InvariantCultureIgnoreCase) == 0);
        }
    }
}
