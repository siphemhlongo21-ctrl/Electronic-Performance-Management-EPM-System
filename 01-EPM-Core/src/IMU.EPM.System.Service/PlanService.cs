using IMU.EPM.System.BE.Interfaces;
using IMU.EPM.System.DTO;
using IMU.EPM.System.BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using IMU.EPM.System.Data.Repositories;
using IMU.EPM.System.Service.Contracts;
using System.Threading.Tasks;
using System.Configuration;
using IMU.EPM.System.BE.Drl;
using System.Text;

namespace IMU.EPM.System.Service
{
    public class PlanService : IPlanService
    {
        private readonly IEpmRepositoryAsync<BE.ReviewPeriod> _periodRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewObjective> _objectiveRepository;
        private readonly IEpmRepositoryAsync<BE.Review> _reviewRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewObjective> _reviewObjectiveRepository;
        private readonly IEpmRepositoryAsync<BE.Competency> _competencyRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewLearningPlan> _learningPlanRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewKeyPerformanceArea> _kpaRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewIndicator> _kpiRepository;
        private readonly IEpmRepositoryAsync<BE.PlanApprovalFile> _approvalFileRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewApproval> _approvalRepository;
        private readonly IDrlRepositoryAsync<BE.Drl.DrlEmployee> _employeeRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewException> _reviewExceptionRepository;
        private readonly IEmployeeService _employeeService;
        private readonly ISecurityService _securityService;
        private readonly MailerService _mailerService;
        private readonly IUnitOfWorkEpmAsync _epmUnitOfWork;
        private readonly NLog.ILogger _logger;
        private readonly string _epmBaseUrl;
        private readonly string _fromEmail;
        public PlanService(IEpmRepositoryAsync<BE.ReviewPeriod> periodRepository
          , IEpmRepositoryAsync<BE.ReviewObjective> objectiveRepository
          , IEpmRepositoryAsync<BE.Review> reviewRepository
          , IEpmRepositoryAsync<BE.ReviewObjective> reviewObjectiveRepository
          , IEpmRepositoryAsync<BE.Competency> competencyRepository
          , IEpmRepositoryAsync<BE.ReviewLearningPlan> learningPlanRepository
          , IEpmRepositoryAsync<BE.ReviewKeyPerformanceArea> kpaRepository
          , IEpmRepositoryAsync<BE.ReviewIndicator> kpiRepository
          , IEpmRepositoryAsync<BE.PlanApprovalFile> approvalFileRepository
          , IEpmRepositoryAsync<BE.ReviewApproval> approvalRepository
          , IDrlRepositoryAsync<BE.Drl.DrlEmployee> employeeRepository
          , IEpmRepositoryAsync<BE.ReviewException> reviewExceptionRepository
          , IEmployeeService employeeService
          , ISecurityService securityService
          , MailerService mailerService
          , IUnitOfWorkEpmAsync epmUnitOfWork
          , NLog.ILogger logger)
        {
            _periodRepository = periodRepository;
            _objectiveRepository = objectiveRepository;
            _reviewRepository = reviewRepository;
            _reviewObjectiveRepository = reviewObjectiveRepository;
            _competencyRepository = competencyRepository;
            _learningPlanRepository = learningPlanRepository;
            _kpaRepository = kpaRepository;
            _kpiRepository = kpiRepository;
            _approvalFileRepository = approvalFileRepository;
            _approvalRepository = approvalRepository;
            _employeeRepository = employeeRepository;
            _reviewExceptionRepository = reviewExceptionRepository;
            _employeeService = employeeService;
            _securityService = securityService;
            _mailerService = mailerService;
            _epmUnitOfWork = epmUnitOfWork;
            _epmBaseUrl = ConfigurationManager.AppSettings["EpmClientBaseUrl"];
            _logger = logger;
            _fromEmail = ConfigurationManager.AppSettings["FromEmailAddress"];
        }

        public IEnumerable<DTO.ReviewPeriod> GetReviewPeriods()
        {
            return _periodRepository.GetReviewPeriods().OrderByDescending(p => p.ReviewPeriodId).Select(p => new DTO.ReviewPeriod
            {
                PeriodId = p.ReviewPeriodId,
                Period = p.Period,
                Active = p.Active,
                PlanCreationStartDate = p.PlanCreationStartDate,
                PlanCreationEndDate = p.PlanCreationEndDate,
                MidTermReviewStartDate = p.MidTermReviewStartDate,
                MidTermReviewEndDate = p.MidTermReviewEndDate,
                FinalReviewStartDate = p.FinalReviewStartDate,
                FinalReviewEndDate = p.FinalReviewEndDate,
                AddedByServiceNumber = p.AddedByServiceNumber,
                DateAdded = p.DateAdded
            });
        }
        public DTO.ReviewPeriod GetActivePeriod()
        {
            BE.ReviewPeriod reviewPeriod = _periodRepository.Queryable().Where(p => p.Active).OrderByDescending(p => p.FinalReviewEndDate).FirstOrDefault();

            DTO.ReviewPeriod period = null;

            if (reviewPeriod != null)
            {
                period = new DTO.ReviewPeriod
                {
                    PeriodId = reviewPeriod.ReviewPeriodId,
                    Period = reviewPeriod.Period,
                    PlanCreationStartDate = reviewPeriod.PlanCreationStartDate,
                    PlanCreationEndDate = reviewPeriod.PlanCreationEndDate,
                    MidTermReviewStartDate = reviewPeriod.MidTermReviewStartDate,
                    MidTermReviewEndDate = reviewPeriod.MidTermReviewEndDate,
                    FinalReviewStartDate = reviewPeriod.FinalReviewStartDate,
                    FinalReviewEndDate = reviewPeriod.FinalReviewEndDate,
                    Active = reviewPeriod.Active,
                    AddedByServiceNumber = reviewPeriod.AddedByServiceNumber,
                    DateAdded = reviewPeriod.DateAdded
                };
            }
            return period;
        }
        public IEnumerable<DTO.ReviewPeriod> GetActivePeriods()
        {
            return _periodRepository
              .Queryable()
              .Where(p => p.Active)
              .OrderByDescending(p => p.ReviewPeriodId)
              .Select(reviewPeriod => new DTO.ReviewPeriod
              {
                  PeriodId = reviewPeriod.ReviewPeriodId,
                  Period = reviewPeriod.Period,
                  PlanCreationStartDate = reviewPeriod.PlanCreationStartDate,
                  PlanCreationEndDate = reviewPeriod.PlanCreationEndDate,
                  MidTermReviewStartDate = reviewPeriod.MidTermReviewStartDate,
                  MidTermReviewEndDate = reviewPeriod.MidTermReviewEndDate,
                  FinalReviewStartDate = reviewPeriod.FinalReviewStartDate,
                  FinalReviewEndDate = reviewPeriod.FinalReviewEndDate,
                  Active = reviewPeriod.Active,
                  AddedByServiceNumber = reviewPeriod.AddedByServiceNumber,
                  DateAdded = reviewPeriod.DateAdded
              })
              .ToList();
        }
        public DTO.ReviewPeriod GetPeriod(int periodId)
        {
            BE.ReviewPeriod reviewPeriod = _periodRepository.Queryable().Where(p => p.ReviewPeriodId == periodId).FirstOrDefault();

            DTO.ReviewPeriod period = null;

            if (reviewPeriod != null)
            {
                period = new DTO.ReviewPeriod
                {
                    PeriodId = reviewPeriod.ReviewPeriodId,
                    Period = reviewPeriod.Period,
                    PlanCreationStartDate = reviewPeriod.PlanCreationStartDate,
                    PlanCreationEndDate = reviewPeriod.PlanCreationEndDate,
                    MidTermReviewStartDate = reviewPeriod.MidTermReviewStartDate,
                    MidTermReviewEndDate = reviewPeriod.MidTermReviewEndDate,
                    FinalReviewStartDate = reviewPeriod.FinalReviewStartDate,
                    FinalReviewEndDate = reviewPeriod.FinalReviewEndDate,
                    Active = reviewPeriod.Active,
                    AddedByServiceNumber = reviewPeriod.AddedByServiceNumber,
                    DateAdded = reviewPeriod.DateAdded
                };
            }
            return period;
        }
        public Task SaveObjectiveAsync(DTO.ReviewObjective objective)
        {
            if (objective == null) throw new ArgumentNullException(nameof(objective));
            BE.ReviewObjective reviewObjective = _objectiveRepository.Queryable().FirstOrDefault(o => o.ReviewId == objective.ReviewId);
            if (reviewObjective != null)
            {
                reviewObjective.DepartmentObjective = objective.DepartmentObjective;
                reviewObjective.JobObjective = objective.JobObjective;
                reviewObjective.AddedByServiceNumber = objective.AddedByServiceNumber;
            }
            else
            {
                reviewObjective = new BE.ReviewObjective
                {
                    ReviewId = objective.ReviewId,
                    DepartmentObjective = objective.DepartmentObjective,
                    JobObjective = objective.JobObjective,
                    AddedByServiceNumber = objective.AddedByServiceNumber,
                    DateAdded = DateTime.Now
                };
            }
            if (!reviewObjective.IsValid) throw new BusinessRuleViolation(reviewObjective.Errors);
            if (IsPlanLocked(reviewObjective.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            if (objective.ReviewObjectiveId == 0)
            {
                BE.ReviewObjective existingObjective = _reviewObjectiveRepository.Queryable().FirstOrDefault(o => o.ReviewId == objective.ReviewId);
                if (existingObjective != null) throw new BusinessRuleViolation("Objective already captured.");
                _objectiveRepository.Insert(reviewObjective);
            }
            else if (objective.ReviewObjectiveId > 0)
            {
                _objectiveRepository.Update(reviewObjective);
            }
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        public Task SavePlanAsync(DTO.Review review)
        {
            if (review == null) throw new ArgumentNullException("Invalid argument.");
            BE.Review reviewEntity = _reviewRepository.Find(review.ReviewId);
            if (reviewEntity != null)
            {
                reviewEntity.ReviewId = review.ReviewId;
                reviewEntity.ServiceNumber = review.ServiceNumber;
                reviewEntity.ReviewPeriodId = review.PeriodId;
                reviewEntity.ManagerServiceNumber = review.ManagerServiceNumber;
                reviewEntity.ModeratorServiceNumber = review.ModeratorServiceNumber;
                reviewEntity.ReviewStatusId = (ReviewStatusEnum)review.ReviewStatusId;
                reviewEntity.DateCreated = review.DateCreated;
                reviewEntity.AddedByServiceNumber = review.AddedByServiceNumber;
            }
            else
            {
                reviewEntity = new BE.Review
                {
                    ReviewId = review.ReviewId,
                    ServiceNumber = review.ServiceNumber,
                    ReviewPeriodId = review.PeriodId,
                    ManagerServiceNumber = review.ManagerServiceNumber,
                    ModeratorServiceNumber = review.ModeratorServiceNumber,
                    ReviewStatusId = ReviewStatusEnum.Creation,
                    DateCreated = DateTime.Now,
                    AddedByServiceNumber = review.AddedByServiceNumber,
                    IsLocked = false
                };
            }
            if (!reviewEntity.IsValid) throw new BusinessRuleViolation(reviewEntity.Errors);
            if (String.Compare(reviewEntity.ServiceNumber, reviewEntity.ManagerServiceNumber, StringComparison.InvariantCultureIgnoreCase) == 0) throw new BusinessRuleViolation("You cannot make changes to your own plan.");
            if (!String.IsNullOrWhiteSpace(reviewEntity.ModeratorServiceNumber))
            {
                if (String.Compare(reviewEntity.ModeratorServiceNumber, reviewEntity.ManagerServiceNumber, StringComparison.InvariantCultureIgnoreCase) == 0) throw new BusinessRuleViolation("You cannot be both line manager and moderator for the same plan.");
                if (String.Compare(reviewEntity.ServiceNumber, reviewEntity.ModeratorServiceNumber, StringComparison.InvariantCultureIgnoreCase) == 0) throw new BusinessRuleViolation("Employee cannot moderate his/her review.");
                DrlEmployee moderator = _employeeRepository.GetByServiceNumber(reviewEntity.ModeratorServiceNumber);
                if (moderator == null) throw new BusinessRuleViolation("Moderator not found.");
                if (moderator.IsManager == null || moderator.IsManager.Value == false) throw new BusinessRuleViolation("Only employees who are managers can be assigned as moderator.");
            }
            DrlEmployee employee = _employeeRepository.GetByServiceNumber(reviewEntity.ServiceNumber);
            if (employee == null) throw new BusinessRuleViolation("Plan could not be saved. Employee not found on DRL.");
            if (String.Compare(employee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) != 0) throw new BusinessRuleViolation("Cannot create plan for a terminated employee.");
            BE.ReviewPeriod period = _periodRepository.Queryable().FirstOrDefault(p => p.ReviewPeriodId == reviewEntity.ReviewPeriodId);
            if (period == null) throw new BusinessRuleViolation("Invalid financial year");
            if (reviewEntity.ReviewId == 0)
            {
                BE.Review existingPlan = _reviewRepository.Queryable().FirstOrDefault(r => r.ServiceNumber == reviewEntity.ServiceNumber && r.ReviewPeriodId == period.ReviewPeriodId);
                if (existingPlan != null) throw new BusinessRuleViolation("Employee already has a plan created for the selected financial year.");

                if (!period.Active) throw new BusinessRuleViolation("The selected financial year is not active.");
                if (period.PlanCreationStartDate > DateTime.Today || period.PlanCreationEndDate < DateTime.Today)
                {
                    if (period.PlanCreationEndDate > employee.DateEngaged)
                    {
                        IEnumerable<BE.ReviewException> exceptions = _reviewExceptionRepository.GetExceptions(review.ManagerServiceNumber, ReviewExceptionTypeEnum.Allowplancreationexistingemployee, period.ReviewPeriodId);
                        if (!exceptions.Any()) throw new BusinessRuleViolation("The period for creating plans may have elapsed or has not started.");
                    }
                }
                _reviewRepository.Insert(reviewEntity);
            }
            else if (reviewEntity.ReviewId > 0)
            {
                if (IsPlanLocked(reviewEntity.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
                _reviewRepository.Update(reviewEntity);
            }
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        private BE.Review GetReview(string serviceNumber, int periodId, bool includeLockedPlans)
        {
            return _reviewRepository.GetReview(serviceNumber, periodId, includeLockedPlans);
        }
        private bool IsPlanLocked(int reviewId)
        {
            BE.Review review = _reviewRepository.GetReview(reviewId, true);

            if (review == null) throw new BusinessRuleViolation("Review may have been deleted or it does not exist.");

            return review.IsLocked;
        }
        public IEnumerable<DTO.Competency> GetCompetencies(int reviewId)
        {
            return _competencyRepository.GetCompitencies(reviewId).Select(c => new DTO.Competency
            {
                ReviewId = c.ReviewId,
                ReviewCompetency = c.ReviewCompetency,
                PerformanceStandard = c.PerformanceStandard,
                Remark = c.Remark,
                CompetencyId = c.CompetencyId,
                AddedByServiceNumber = c.AddedByServiceNumber,
                DateAdded = c.DateAdded
            });
        }
        public Task SaveCompetencyAsync(DTO.Competency competency)
        {
            if (competency == null) throw new ArgumentNullException(nameof(competency));
            BE.Competency reviewCompetency = _competencyRepository.Queryable().FirstOrDefault(c => c.CompetencyId == competency.CompetencyId);
            if (reviewCompetency != null)
            {
                reviewCompetency.ReviewCompetency = competency.ReviewCompetency;
                reviewCompetency.PerformanceStandard = competency.PerformanceStandard;
                reviewCompetency.Remark = competency.Remark;
                reviewCompetency.AddedByServiceNumber = competency.AddedByServiceNumber;
            }
            else
            {
                reviewCompetency = new BE.Competency
                {
                    ReviewCompetency = competency.ReviewCompetency,
                    PerformanceStandard = competency.PerformanceStandard,
                    Remark = competency.Remark,
                    ReviewId = competency.ReviewId,
                    AddedByServiceNumber = competency.AddedByServiceNumber,
                    DateAdded = DateTime.Now
                };
            }
            if (!reviewCompetency.IsValid) throw new BusinessRuleViolation(reviewCompetency.Errors);
            if (IsPlanLocked(reviewCompetency.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            if (reviewCompetency.CompetencyId == 0)
            {
                _competencyRepository.Insert(reviewCompetency);
            }
            else if (reviewCompetency.CompetencyId > 0)
            {
                _competencyRepository.Update(reviewCompetency);
            }
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        public Task SaveLearningPlanAsync(DTO.ReviewLearningPlan learningPlan)
        {
            if (learningPlan == null) throw new ArgumentNullException($"Argument {nameof(learningPlan)} should not be null.");
            BE.ReviewLearningPlan reviewLearningPlan = _learningPlanRepository.Queryable().FirstOrDefault(l => l.LearningPlanId == learningPlan.LearningPlanId);
            if (reviewLearningPlan != null)
            {
                reviewLearningPlan.SkillsPerformanceGap = learningPlan.SkillsPerformanceGap;
                reviewLearningPlan.ModeOfDelivery = learningPlan.ModeOfDelivery;
                reviewLearningPlan.OutcomeExpected = learningPlan.OutcomeExpected;
                reviewLearningPlan.TrainingDevelopmentActivity = learningPlan.TrainingDevelopmentActivity;
                reviewLearningPlan.StartDate = learningPlan.StartDate;
                reviewLearningPlan.EndDate = learningPlan.EndDate;
                reviewLearningPlan.OpportunityCreated = learningPlan.OpportunityCreated;
                reviewLearningPlan.SupportPerson = learningPlan.SupportPerson;
                reviewLearningPlan.AddedByServiceNumber = learningPlan.AddedByServiceNumber;
            }
            else
            {
                reviewLearningPlan = new BE.ReviewLearningPlan
                {
                    ReviewId = learningPlan.ReviewId,
                    SkillsPerformanceGap = learningPlan.SkillsPerformanceGap,
                    ModeOfDelivery = learningPlan.ModeOfDelivery,
                    OutcomeExpected = learningPlan.OutcomeExpected,
                    TrainingDevelopmentActivity = learningPlan.TrainingDevelopmentActivity,
                    StartDate = learningPlan.StartDate,
                    EndDate = learningPlan.EndDate,
                    OpportunityCreated = learningPlan.OpportunityCreated,
                    SupportPerson = learningPlan.SupportPerson,
                    AddedByServiceNumber = learningPlan.AddedByServiceNumber,
                    DateAdded = DateTime.Now
                };
            }
            if (!reviewLearningPlan.IsValid) throw new BusinessRuleViolation(reviewLearningPlan.Errors);
            if (IsPlanLocked(reviewLearningPlan.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            if (reviewLearningPlan.LearningPlanId == 0)
            {
                _learningPlanRepository.Insert(reviewLearningPlan);
            }
            else if (reviewLearningPlan.LearningPlanId > 0)
            {
                _learningPlanRepository.Update(reviewLearningPlan);
            }
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        public Task DeleteLearningPlanAsync(int learningPlanId)
        {
            BE.ReviewLearningPlan learningPlan = _learningPlanRepository.Queryable().FirstOrDefault(l => l.LearningPlanId == learningPlanId);
            if (learningPlan == null) return Task.FromResult(0);
            if (IsPlanLocked(learningPlan.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            _learningPlanRepository.Delete(learningPlan.LearningPlanId);
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        public IEnumerable<DTO.ReviewLearningPlan> GetLearningPlans(int reviewId)
        {
            return _learningPlanRepository.GetLearningPlans(reviewId).Select(learningPlan => new DTO.ReviewLearningPlan
            {
                LearningPlanId = learningPlan.LearningPlanId,
                ReviewId = learningPlan.ReviewId,
                SkillsPerformanceGap = learningPlan.SkillsPerformanceGap,
                ModeOfDelivery = learningPlan.ModeOfDelivery,
                OutcomeExpected = learningPlan.OutcomeExpected,
                TrainingDevelopmentActivity = learningPlan.TrainingDevelopmentActivity,
                StartDate = learningPlan.StartDate,
                EndDate = learningPlan.EndDate,
                OpportunityCreated = learningPlan.OpportunityCreated,
                SupportPerson = learningPlan.SupportPerson,
                AddedByServiceNumber = learningPlan.AddedByServiceNumber,
                DateAdded = learningPlan.DateAdded
            });
        }
        public Task DeleteCompetencyAsync(int competencyId)
        {
            BE.Competency competency = _competencyRepository.Queryable().FirstOrDefault(c => c.CompetencyId == competencyId);
            if (competency == null) return Task.FromResult(0);
            if (IsPlanLocked(competency.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            _competencyRepository.Delete(competency.CompetencyId);
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        public DTO.ReviewObjective GetReviewObjective(int reviewId)
        {
            BE.ReviewObjective objective = _reviewObjectiveRepository.GetReviewObjective(reviewId);

            DTO.ReviewObjective reviewObjective = null;
            if (objective != null)
            {
                reviewObjective = new DTO.ReviewObjective
                {
                    ReviewId = objective.ReviewId,
                    ReviewObjectiveId = objective.ReviewObjectiveId,
                    DepartmentObjective = objective.DepartmentObjective,
                    JobObjective = objective.JobObjective,
                    AddedByServiceNumber = objective.AddedByServiceNumber,
                    DateAdded = objective.DateAdded
                };
            }
            return reviewObjective;
        }
        public DTO.Review GetPlan(string serviceNumber, int periodId)
        {
            BE.Review review = GetReview(serviceNumber, periodId, false);

            return review != null
              ? new DTO.Review
              {
                  PeriodId = review.ReviewPeriodId,
                  ServiceNumber = review.ServiceNumber,
                  ManagerServiceNumber = review.ManagerServiceNumber,
                  ModeratorServiceNumber = review.ModeratorServiceNumber,
                  ReviewId = review.ReviewId,
                  ReviewStatusId = (int)review.ReviewStatusId,
                  AddedByServiceNumber = review.AddedByServiceNumber,
                  DateCreated = review.DateCreated,
                  IsLocked = review.IsLocked
              }
              : null;
        }
        public DTO.Review GetPlan(string serviceNumber, int periodId, DTO.ReviewStageEnum reviewStage)
        {
            BE.Review review = GetReview(serviceNumber, periodId, false);
            if (review == null) return null;

            switch (reviewStage)
            {
                case ReviewStageEnum.PlanCreation:
                    if (review.ReviewStatusId > ReviewStatusEnum.Pendingapproval)
                    {
                        review = _reviewRepository.Queryable()
                         .FirstOrDefault(r => r.ServiceNumber == serviceNumber && r.ReviewPeriodId == periodId && r.ReviewStatusId == ReviewStatusEnum.Pendingmidtermreview && r.IsLocked == true);
                    }
                    break;
                case ReviewStageEnum.Midterm:
                    if (review.ReviewStatusId > ReviewStatusEnum.Pendingmidtermsignature)
                    {
                        review = _reviewRepository.Queryable()
                         .FirstOrDefault(r => r.ServiceNumber == serviceNumber && r.ReviewPeriodId == periodId && r.ReviewStatusId == ReviewStatusEnum.Pendingfinalreview && r.IsLocked == true);
                    }
                    break;

            }

            return review != null
              ? new DTO.Review
              {
                  PeriodId = review.ReviewPeriodId,
                  ServiceNumber = review.ServiceNumber,
                  ManagerServiceNumber = review.ManagerServiceNumber,
                  ModeratorServiceNumber = review.ModeratorServiceNumber,
                  ReviewId = review.ReviewId,
                  ReviewStatusId = (int)review.ReviewStatusId,
                  AddedByServiceNumber = review.AddedByServiceNumber,
                  DateCreated = review.DateCreated,
                  IsLocked = review.IsLocked
              }
              : null;
        }
        public DTO.Review GetPlan(int reviewId)
        {
            BE.Review review = _reviewRepository.GetReview(reviewId, true);

            return review != null
              ? new DTO.Review
              {
                  PeriodId = review.ReviewPeriodId,
                  ServiceNumber = review.ServiceNumber,
                  ManagerServiceNumber = review.ManagerServiceNumber,
                  ModeratorServiceNumber = review.ModeratorServiceNumber,
                  ReviewId = review.ReviewId,
                  ReviewStatusId = (int)review.ReviewStatusId,
                  AddedByServiceNumber = review.AddedByServiceNumber,
                  DateCreated = review.DateCreated,
                  IsLocked = review.IsLocked
              }
              : null;
        }
        public Task SaveKpaAsync(DTO.ReviewKeyPerformanceArea kpa)
        {
            if (kpa == null) throw new ArgumentNullException(nameof(kpa));
            if (IsPlanLocked(kpa.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            BE.ReviewKeyPerformanceArea reviewKpa = _kpaRepository.Queryable().FirstOrDefault(k => k.ReviewKeyPerformanceAreaId == kpa.ReviewKeyPerformanceAreaId);
            if (reviewKpa != null)
            {
                reviewKpa.KeyPerformanceArea = kpa.KeyPerformanceArea;
                reviewKpa.AddedByServiceNumber = kpa.AddedByServiceNumber;
                reviewKpa.ManagerComment = kpa.ManagerComment;
                reviewKpa.ModeratorComment = kpa.ModeratorComment;
                reviewKpa.Weighting = kpa.Weighting;
            }
            else
            {
                reviewKpa = new BE.ReviewKeyPerformanceArea
                {
                    KeyPerformanceArea = kpa.KeyPerformanceArea,
                    ReviewId = kpa.ReviewId,
                    AddedByServiceNumber = kpa.AddedByServiceNumber,
                    DateAdded = DateTime.Now,
                    ManagerComment = kpa.ManagerComment,
                    ModeratorComment = kpa.ModeratorComment,
                    Weighting = kpa.Weighting,
                };
            }
            if (!reviewKpa.IsValid) throw new BusinessRuleViolation(reviewKpa.Errors);
            if (!reviewKpa.Weighting.HasValue) throw new BusinessRuleViolation("KPA weighting is required.");
            if (reviewKpa.Weighting.Value >= 100) throw new BusinessRuleViolation("KPA weighting should be less than 100%.");
            if (reviewKpa.ReviewKeyPerformanceAreaId == 0)
            {
                IEnumerable<BE.ReviewKeyPerformanceArea> kpas = _kpaRepository.Queryable().Where(k => k.ReviewId == reviewKpa.ReviewId);
                int currentWeightingTotal = kpas.Where(k => k.Weighting.HasValue).Select(k => k.Weighting).Sum() ?? 0;
                int totalWeighting = currentWeightingTotal + reviewKpa.Weighting.Value;
                if (totalWeighting > 100) throw new BusinessRuleViolation("The total weighting for KPAs should be 100%.");
                int numberOfKpas = kpas.Count();
                if (numberOfKpas >= 7) throw new BusinessRuleViolation("A plan can only have up to 7 KPAs.");
                _kpaRepository.Insert(reviewKpa);
            }
            else
            {
                IEnumerable<BE.ReviewKeyPerformanceArea> kpas = _kpaRepository.Queryable().Where(k => k.ReviewId == reviewKpa.ReviewId && k.ReviewKeyPerformanceAreaId != reviewKpa.ReviewKeyPerformanceAreaId);
                int totalWeightingExcluding = kpas.Where(k => k.Weighting.HasValue).Select(k => k.Weighting).Sum() ?? 0;
                int totalWeighting = totalWeightingExcluding + reviewKpa.Weighting.Value;
                if (totalWeighting > 100) throw new BusinessRuleViolation("The total weighting for KPAs should be 100%.");
                _kpaRepository.Update(reviewKpa);
            }
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }

        private void ValidateTotalKPIWeigtingsForKPA(int reviewKeyPerformanceAreaId)
        {
            int totalWeighting = (from a in _kpaRepository.Queryable()
                                  from i in a.ReviewIndicators
                                  where a.ReviewKeyPerformanceAreaId == reviewKeyPerformanceAreaId
                                  select (int?)i.Weighting).Sum() ?? 0;
            if (totalWeighting > 100) throw new BusinessRuleViolation("The KPI weightings should have a total weighting of 100%.");
        }
        public IEnumerable<DTO.ReviewKeyPerformanceArea> GetKpas(int reviewId)
        {
            return _kpaRepository.GetPerformanceAreas(reviewId).Select(a => new DTO.ReviewKeyPerformanceArea
            {
                ReviewKeyPerformanceAreaId = a.ReviewKeyPerformanceAreaId,
                ReviewId = a.ReviewId,
                KeyPerformanceArea = a.KeyPerformanceArea,
                ManagerComment = a.ManagerComment,
                ModeratorComment = a.ModeratorComment,
                DateAdded = a.DateAdded,
                Weighting = a.Weighting,
                AddedByServiceNumber = a.AddedByServiceNumber,
                ReviewIndicators = a.ReviewIndicators.Select(r => new DTO.ReviewIndicator
                {
                    ReviewKeyPerformanceAreaId = r.ReviewKeyPerformanceAreaId,
                    ReviewIndicatorId = r.ReviewIndicatorId,
                    Indicator = r.Indicator,
                    Weighting = r.Weighting,
                    MidTermScore = r.MidTermScore,
                    MidTermWeightedScore = r.MidTermWeightedScore,
                    FinalScore = r.FinalScore,
                    FinalWeightedScore = r.FinalWeightedScore,
                    AddedByServiceNumber = r.AddedByServiceNumber,
                    DateAdded = r.DateAdded
                })
            }).ToList();
        }
        public Task DeleteKpaAsync(int keyPerformanceAreaId)
        {
            BE.ReviewKeyPerformanceArea kpa = _kpaRepository.Queryable().FirstOrDefault(k => k.ReviewKeyPerformanceAreaId == keyPerformanceAreaId);
            if (kpa == null) return Task.FromResult(0);
            if (IsPlanLocked(kpa.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            _kpiRepository.DeleteKpis(kpa.ReviewKeyPerformanceAreaId);
            _kpaRepository.Delete(kpa.ReviewKeyPerformanceAreaId);
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        public Task SaveKpiAsync(DTO.ReviewIndicator indicator)
        {
            if (indicator == null) throw new ArgumentNullException("indicator");
            BE.ReviewIndicator reviewIndicator = _kpiRepository.Include(k => k.ReviewKeyPerformanceArea.Review).FirstOrDefault(k => k.ReviewIndicatorId == indicator.ReviewIndicatorId);
            if (reviewIndicator != null)
            {
                reviewIndicator.ReviewKeyPerformanceAreaId = indicator.ReviewKeyPerformanceAreaId;
                reviewIndicator.Indicator = indicator.Indicator;
                reviewIndicator.AddedByServiceNumber = indicator.AddedByServiceNumber;
                reviewIndicator.Weighting = indicator.Weighting;
                reviewIndicator.MidTermScore = indicator.MidTermScore;
                reviewIndicator.MidTermWeightedScore = indicator.MidTermWeightedScore;
                reviewIndicator.FinalScore = indicator.FinalScore;
                reviewIndicator.FinalWeightedScore = indicator.FinalWeightedScore;
            }
            else
            {
                reviewIndicator = new BE.ReviewIndicator
                {
                    ReviewKeyPerformanceAreaId = indicator.ReviewKeyPerformanceAreaId,
                    ReviewIndicatorId = indicator.ReviewIndicatorId,
                    Indicator = indicator.Indicator,
                    AddedByServiceNumber = indicator.AddedByServiceNumber,
                    Weighting = indicator.Weighting,
                    MidTermScore = indicator.MidTermScore,
                    MidTermWeightedScore = indicator.MidTermWeightedScore,
                    FinalScore = indicator.FinalScore,
                    FinalWeightedScore = indicator.FinalWeightedScore,
                    DateAdded = DateTime.Now
                };
            }
            if (!reviewIndicator.IsValid) throw new BusinessRuleViolation(reviewIndicator.Errors);
            BE.Review review = _kpaRepository.Include(k => k.Review).Where(k => k.ReviewKeyPerformanceAreaId == reviewIndicator.ReviewKeyPerformanceAreaId).Select(k => k.Review).FirstOrDefault();
            if (review == null) throw new BusinessRuleViolation("Invalid review.");
            IEnumerable<BE.ReviewIndicator> indicators = reviewIndicator.ReviewIndicatorId > 0
              ? _kpiRepository.Queryable()
                .Where(k => k.ReviewKeyPerformanceAreaId == reviewIndicator.ReviewKeyPerformanceAreaId && k.ReviewIndicatorId != reviewIndicator.ReviewIndicatorId)
                : _kpiRepository.Queryable()
                .Where(k => k.ReviewKeyPerformanceAreaId == reviewIndicator.ReviewKeyPerformanceAreaId);
            int totalWeight = indicators.Sum(k => k.Weighting) + reviewIndicator.Weighting;
            if (totalWeight > 100) throw new BusinessRuleViolation("The total indicator weighting for each kpa should not be greater than 100%.");
            if (reviewIndicator.ReviewIndicatorId == 0)
            {
                _kpiRepository.Insert(reviewIndicator);
            }
            else
            {
                _kpiRepository.Update(reviewIndicator);
            }
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        public IEnumerable<DTO.ReviewIndicator> GetIndicators(int reviewPerformanceAreaId)
        {
            return _kpiRepository.GetIndicators(reviewPerformanceAreaId).Select(i => new DTO.ReviewIndicator
            {
                ReviewIndicatorId = i.ReviewIndicatorId,
                ReviewKeyPerformanceAreaId = i.ReviewKeyPerformanceAreaId,
                Indicator = i.Indicator,
                AddedByServiceNumber = i.AddedByServiceNumber,
                DateAdded = i.DateAdded
            }).ToList();
        }
        public Task DeleteKpiAsync(int performanceIndicatorId, string userServiceNumber)
        {
            BE.ReviewIndicator indicator = _kpiRepository.Include(k => k.ReviewKeyPerformanceArea).FirstOrDefault(k => k.ReviewIndicatorId == performanceIndicatorId);
            if (indicator == null) throw new BusinessRuleViolation("Could not find KPI to delete.");
            if (IsPlanLocked(indicator.ReviewKeyPerformanceArea.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            indicator.DateAdded = DateTime.Now;
            indicator.AddedByServiceNumber = userServiceNumber;
            _kpiRepository.Update(indicator);
            _kpiRepository.Delete(indicator);
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        public async Task ApprovePlanOnBehalfOfEmployeeAsync(DTO.PlanApprovalFile file, string approverServiceNumber)
        {
            if (file == null) throw new ArgumentException(nameof(file));
            if (string.IsNullOrWhiteSpace(file.FileBase64)) throw new BusinessRuleViolation("No file uploaded.");
            BE.Review review = _reviewRepository.Find(file.ReviewId);
            if (review == null) throw new BusinessRuleViolation("Plan may have been deleted or does not exist");
            if (review.IsLocked) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            DTO.PlanApprovalFile approvalFile = GetPlanApprovalFile(file.ReviewId, file.PlanApprovalStageId);
            if (approvalFile != null) throw new BusinessRuleViolation("File already uploaded.");
            var planApprovalFile = new BE.PlanApprovalFile
            {
                PlanApprovalFileId = file.PlanApprovalFileId,
                ReviewId = file.ReviewId,
                FileName = file.FileName,
                AddedBy = approverServiceNumber,
                DateAdded = DateTime.Now,
                PlanApprovalStageId = (PlanApprovalStageEnum)file.PlanApprovalStageId
            };
            if (!planApprovalFile.IsValid) throw new BusinessRuleViolation(planApprovalFile.Errors);
            SPFiles.UploadFile(file, out string sharePointLink);
            planApprovalFile.SharepointLink = sharePointLink;
            _approvalFileRepository.Insert(planApprovalFile);
            PlanApprovalStageEnum planApprovalStage = PlanApprovalStageEnum.None;
            switch (review.ReviewStatusId)
            {
                case ReviewStatusEnum.Creation:
                case ReviewStatusEnum.Pendingapproval:
                    planApprovalStage = PlanApprovalStageEnum.Plancreation;
                    review.ReviewStatusId = ReviewStatusEnum.Pendingmidtermreview;
                    break;
                case ReviewStatusEnum.Pendingmidtermreview:
                case ReviewStatusEnum.Pendingmidtermsignature:
                    planApprovalStage = PlanApprovalStageEnum.Midterm;
                    review.ReviewStatusId = ReviewStatusEnum.Pendingfinalreview;
                    break;
                case ReviewStatusEnum.Pendingfinalreview:
                case ReviewStatusEnum.Pendingfinalsignature:
                    planApprovalStage = PlanApprovalStageEnum.Finalreview;
                    review.ReviewStatusId = ReviewStatusEnum.Pendingmoderation;
                    break;
                case ReviewStatusEnum.Pendingmoderationsignature:
                    planApprovalStage = PlanApprovalStageEnum.Moderation;
                    review.ReviewStatusId = ReviewStatusEnum.Complete;
                    break;
            }
            review.IsLocked = false;
            var approval = new BE.ReviewApproval
            {
                ReviewId = file.ReviewId,
                ReviewStatusId = review.ReviewStatusId,
                Approved = true,
                DateOfApproval = DateTime.Now,
                ApproverServiceNumber = approverServiceNumber
            };
            if (!approval.IsValid) throw new BusinessRuleViolation(approval.Errors);
            _reviewRepository.Update(review);
            _approvalRepository.Insert(approval);
            await _epmUnitOfWork.SaveChangesAsync();
            await ClonePlanAsync(file.ReviewId, (int)planApprovalStage);
            if (review.ReviewStatusId == ReviewStatusEnum.Pendingmoderation) await SendReviewModerationRequestlEmailAsync(review);
        }

        private DTO.PlanApprovalFile GetPlanApprovalFile(int reviewId, int planApprovalStageId)
        {
            if (!Enum.IsDefined(typeof(PlanApprovalStageEnum), planApprovalStageId)) throw new BusinessRuleViolation("Invalid review stage.");
            var approvalStage = (PlanApprovalStageEnum)planApprovalStageId;
            BE.PlanApprovalFile planApprovalFile = _approvalFileRepository.Queryable().FirstOrDefault(p => p.ReviewId == reviewId && p.PlanApprovalStageId == approvalStage);
            if (planApprovalFile == null) return null;
            BE.Drl.DrlEmployee employee = _employeeRepository.GetByServiceNumber(planApprovalFile.AddedBy);
            return new DTO.PlanApprovalFile
            {
                AddedByFullName = employee != null ? $"{Helper.ToPascalCase(employee.FirstName)} {Helper.ToPascalCase(employee.Surname)}"
              : String.Empty,
                AddedBy = planApprovalFile.AddedBy,
                FileName = planApprovalFile.FileName,
                DateAdded = planApprovalFile.DateAdded,
                ReviewId = planApprovalFile.ReviewId,
                PlanApprovalStageId = (int)planApprovalFile.PlanApprovalStageId,
                PlanApprovalFileId = planApprovalFile.PlanApprovalFileId
            };
        }
        private async Task SendReviewModerationRequestlEmailAsync(BE.Review review)
        {
            EmailDetails emailDetails = GetEmailDetails(review);

            DrlEmployee moderator = _employeeRepository.Queryable().FirstOrDefault(e => e.ServiceNumber == review.ModeratorServiceNumber);
            if (moderator == null) throw new BusinessRuleViolation("No email sent to moderator because could not find the moderator for employee.");
            var moderationLink = _epmBaseUrl + $"review/{review.ReviewId}/moderation";
            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { moderator.Email },
                    From = emailDetails.Manager.Email,
                    Subject = String.Format(NotificationMessage.ReviewModerationRequestSubject),
                    Body = String.Format(NotificationMessage.ReviewModerationRequestBody
                , Helper.ToPascalCase(moderator.FirstName)
                , Helper.ToPascalCase(moderator.Surname)
                , Helper.ToPascalCase(emailDetails.Employee.FirstName)
                , Helper.ToPascalCase(emailDetails.Employee.Surname)
                , emailDetails.Period.Period
                , moderationLink
                , Helper.ToPascalCase(emailDetails.Manager.FirstName)
                , Helper.ToPascalCase(emailDetails.Manager.Surname))
                }
            };

            await _mailerService.SendAsync(mailDto);
        }
        private async Task SendModerationReviewSignOffEmailToManagerAsync(BE.Review review, string moderatorServiceNumber)
        {
            EmailDetails emailDetails = GetEmailDetails(review);
            DrlEmployee moderator = _employeeRepository.Queryable().FirstOrDefault(e => e.ServiceNumber == moderatorServiceNumber);

            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Manager.Email },
                    From = moderator.Email,
                    Subject = String.Format(NotificationMessage.ModerationReviewSignOffSubject
               , emailDetails.Period.Period),
                    Body = String.Format(NotificationMessage.ModerationReviewSignOfBody
               , Helper.ToPascalCase(emailDetails.Manager.FirstName)
               , Helper.ToPascalCase(emailDetails.Manager.Surname)
               , Helper.ToPascalCase(emailDetails.Employee.FirstName)
               , Helper.ToPascalCase(emailDetails.Employee.Surname)
               , emailDetails.Period.Period
               , Helper.ToPascalCase(moderator.FirstName)
               , Helper.ToPascalCase(moderator.Surname)
               )
                }
            };

            await _mailerService.SendAsync(mailDto);
        }
        public async Task ApprovePlanAsync(int reviewId, string approverServiceNumber)
        {
            BE.Review review = _reviewRepository.Find(reviewId);
            if (review == null) throw new BusinessRuleViolation("Plan may have been deleted or does not exist");

            if (review.IsLocked) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");

            if (review.ReviewStatusId != ReviewStatusEnum.Pendingapproval) throw new BusinessRuleViolation("Plan cannot be approved at the current state.");

            review.ReviewStatusId = ReviewStatusEnum.Pendingmidtermreview;
            review.IsLocked = false;

            var approval = new BE.ReviewApproval
            {
                ReviewId = reviewId,
                ReviewStatusId = review.ReviewStatusId,
                Approved = true,
                DateOfApproval = DateTime.Now,
                ApproverServiceNumber = approverServiceNumber
            };

            if (!approval.IsValid) throw new BusinessRuleViolation(approval.Errors);

            if (!IsPlanCreationComplete(reviewId)) throw new BusinessRuleViolation("Plan has changed since the approval was sent. Please request your line manager to complete plan and resend approval request.");
            _reviewRepository.Update(review);
            _approvalRepository.Insert(approval);
            await _epmUnitOfWork.SaveChangesAsync();

            await ClonePlanAsync(reviewId, (int)PlanApprovalStageEnum.Plancreation);

            await SendPlanApprovalEmailAsync(review);

        }
        private PlanApprovalStageEnum GetPlanApprovalStage(ReviewStatusEnum reviewStatus)
        {
            switch (reviewStatus)
            {
                case ReviewStatusEnum.Creation:
                case ReviewStatusEnum.Pendingapproval:
                    return PlanApprovalStageEnum.Plancreation;
                case ReviewStatusEnum.Pendingmidtermreview:
                case ReviewStatusEnum.Pendingmidtermsignature:
                    return PlanApprovalStageEnum.Midterm;
                case ReviewStatusEnum.Pendingfinalreview:
                case ReviewStatusEnum.Pendingfinalsignature:
                    return PlanApprovalStageEnum.Finalreview;
                case ReviewStatusEnum.Pendingmoderation:
                case ReviewStatusEnum.Pendingmanagermoderationsignature:
                case ReviewStatusEnum.Pendingmoderationsignature:
                    return PlanApprovalStageEnum.Moderation;
                default:
                    throw new BusinessRuleViolation("Invalid plan approval stage.");
            }
        }
        private async Task SendPlanApprovalEmailAsync(BE.Review review)
        {
            EmailDetails emailDetails = GetEmailDetails(review);

            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Manager.Email },
                    From = emailDetails.Employee.Email,
                    Subject = String.Format(NotificationMessage.PlanApprovalSubject),
                    Body = String.Format(NotificationMessage.PlanApprovalBody
                , Helper.ToPascalCase(emailDetails.Manager.FirstName)
                , Helper.ToPascalCase(emailDetails.Manager.Surname)
                , emailDetails.Period.Period
                , Helper.ToPascalCase(emailDetails.Employee.FirstName)
                , Helper.ToPascalCase(emailDetails.Employee.Surname))
                }
            };

            await _mailerService.SendAsync(mailDto);
        }
        private async Task ClonePlanAsync(int oldReviewId, int planApprovalStageId)
        {
            try
            {
                await _reviewRepository.CloneReviewAsync(oldReviewId, planApprovalStageId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "An error occured cloning plan.");
                throw new BusinessRuleViolation("Could not clone the plan. There was an issue cloning the plan.");
            }
        }
        public async Task RejectPlanAsync(DTO.ReviewApproval approval)
        {
            if (approval == null) throw new ArgumentNullException();

            var reviewApproval = new BE.ReviewApproval
            {
                ReviewApprovalId = approval.ReviewApprovalId,
                ReviewId = approval.ReviewId,
                ReviewStatusId = (ReviewStatusEnum)approval.ReviewStatusId,
                Approved = approval.Approved,
                DateOfApproval = DateTime.Now,
                ApproverServiceNumber = approval.ApproverServiceNumber,
                Comment = approval.Comment
            };

            if (!reviewApproval.IsValid) throw new BusinessRuleViolation(reviewApproval.Errors);

            if (IsPlanLocked(reviewApproval.ReviewId)) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");

            if (String.IsNullOrEmpty(reviewApproval.Comment)) throw new BusinessRuleViolation("Comment is required when you reject plan.");

            _approvalRepository.Insert(reviewApproval);
            _epmUnitOfWork.SaveChanges();

            BE.Review review = _reviewRepository.Find(approval.ReviewId);
            if (review != null) await SendPlanRejectionEmailAsync(review, approval.Comment);
        }
        private async Task SendPlanRejectionEmailAsync(BE.Review review, string comment)
        {
            EmailDetails emailDetails = GetEmailDetails(review);

            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Manager.Email },
                    From = emailDetails.Employee.Email,
                    Subject = NotificationMessage.PlanRejectionNotificationSubject,
                    Body = String.Format(NotificationMessage.PlanRejectionNotificationBody
                , Helper.ToPascalCase(emailDetails.Manager.FirstName)
                , Helper.ToPascalCase(emailDetails.Manager.Surname)
                , emailDetails.Period.Period
                , comment
                , Helper.ToPascalCase(emailDetails.Employee.FirstName)
                , Helper.ToPascalCase(emailDetails.Employee.Surname)
                )
                }
            };
            await _mailerService.SendAsync(mailDto);
        }
        public async Task SendPlanForEmployeeApprovalAsync(int reviewId)
        {
            BE.Review review = _reviewRepository.Find(reviewId);
            if (review == null) throw new BusinessRuleViolation("Plan may have been deleted or does not exist");
            if (review.IsLocked) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            if (review.ReviewStatusId > ReviewStatusEnum.Pendingapproval) throw new BusinessRuleViolation("Plan has already been approved.");
            DrlEmployee employee = _employeeRepository.GetByServiceNumber(review.ServiceNumber);
            if (employee == null) throw new BusinessRuleViolation("Employee not found on DRL.");
            if (!Helper.ValidEmail(employee.Email)) throw new BusinessRuleViolation("Employee does not have a valid email.");

            review.ReviewStatusId = ReviewStatusEnum.Pendingapproval;
            _reviewRepository.Update(review);
            _epmUnitOfWork.SaveChanges();

            await SendPlanApprovalRequestEmailAsync(review);
        }
        private async Task SendPlanApprovalRequestEmailAsync(BE.Review review)
        {
            EmailDetails emailDetails = GetEmailDetails(review);

            var planLink = _epmBaseUrl + $"plan/{review.ReviewId}/approval";
            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Employee.Email },
                    From = emailDetails.Manager.Email,
                    Subject = String.Format(NotificationMessage.PlanApprovalRequestSubject, emailDetails.Period.Period),
                    Body = String.Format(NotificationMessage.PlanApprovalRequestBody
                , Helper.ToPascalCase(emailDetails.Employee.FirstName)
                , Helper.ToPascalCase(emailDetails.Employee.Surname)
                , planLink
                , Helper.ToPascalCase(emailDetails.Manager.FirstName)
                , Helper.ToPascalCase(emailDetails.Manager.Surname))
                }
            };

            await _mailerService.SendAsync(mailDto);
        }
        private EmailDetails GetEmailDetails(BE.Review review)
        {
            List<BE.Drl.DrlEmployee> employees = _employeeRepository.GetByEmployeeAndManager(review.ServiceNumber, review.ManagerServiceNumber).ToList();
            if (employees.Count != 2) throw new BusinessRuleViolation("Missing employee details.");

            BE.Drl.DrlEmployee employee = employees.FirstOrDefault(x => x.ServiceNumber == review.ServiceNumber);
            BE.Drl.DrlEmployee manager = employees.FirstOrDefault(e => e.ServiceNumber == review.ManagerServiceNumber);

            BE.ReviewPeriod period = _periodRepository.Queryable().FirstOrDefault(p => p.ReviewPeriodId == review.ReviewPeriodId);

            return new EmailDetails
            {
                Employee = employee,
                Manager = manager,
                Period = period
            };
        }
        public bool IsPlanCreationComplete(int reviewId)
        {
            DTO.ReviewObjective objective = GetReviewObjective(reviewId);
            if (objective == null) return false;

            IEnumerable<DTO.Competency> competencies = GetCompetencies(reviewId);
            if (!competencies.Any()) return false;

            IEnumerable<DTO.ReviewLearningPlan> learningPlans = GetLearningPlans(reviewId);
            if (!learningPlans.Any()) return false;

            IEnumerable<BE.ReviewKeyPerformanceArea> kpas = _kpaRepository.Include(k => k.ReviewIndicators).Where(k => k.ReviewId == reviewId);

            if (!kpas.Any()) return false;

            if (kpas.Count() < 2) return false;

            var totalKpaWeighting = 0;
            bool hasInvalidKpiWeighting = false;
            foreach (var kpa in kpas)
            {
                if (!kpa.ReviewIndicators.Any()) return false;
                totalKpaWeighting += kpa.Weighting ?? 0;
                hasInvalidKpiWeighting = kpa.ReviewIndicators.Sum(i => i.Weighting) != 100;
            }
            if (hasInvalidKpiWeighting) return false;
            if (totalKpaWeighting != 100) return false;

            return true;
        }
        public DTO.PlanCompleteResult IsPlanCreationApprovable(int reviewId)
        {
            var result = new DTO.PlanCompleteResult { Complete = true, Issues = new List<string>() };

            BE.ReviewObjective objective = _reviewObjectiveRepository.Queryable().FirstOrDefault(o => o.ReviewId == reviewId);
            if (objective == null)
            {
                result.Complete = false;
                result.Issues.Add("The plan objectives have not been captured.");
            }

            IEnumerable<BE.Competency> competencies = _competencyRepository.Queryable().Where(c => c.ReviewId == reviewId);
            if (!competencies.Any())
            {
                result.Complete = false;
                result.Issues.Add("No competencies have been captured.");
            }

            IEnumerable<BE.ReviewLearningPlan> learningPlans = _learningPlanRepository.Queryable().Where(l => l.ReviewId == reviewId);
            if (!learningPlans.Any())
            {
                result.Complete = false;
                result.Issues.Add("No learning plan has been captured.");
            }

            IEnumerable<BE.ReviewKeyPerformanceArea> kpas = _kpaRepository
              .Include(x => x.ReviewIndicators)
              .Where(x => x.ReviewId == reviewId);

            if (!kpas.Any())
            {
                result.Complete = false;
                result.Issues.Add("No KPAs have been captured.");
            }
            else
            {
                if (kpas.Count() < 2)
                {
                    result.Complete = false;
                    result.Issues.Add("The number of KPAs capture should be between 2 and 7.");
                }

                var totalWeigting = 0;
                foreach (var kpa in kpas)
                {
                    if (!kpa.ReviewIndicators.Any())
                    {
                        result.Complete = false;
                        result.Issues.Add("Each KPA should have at least one KPI.");
                        break;
                    }
                    totalWeigting += kpa.ReviewIndicators.Sum(k => k.Weighting);
                }

                if (totalWeigting != 100)
                {
                    result.Complete = false;
                    result.Issues.Add("Total weighting should equal 100.");
                }
            }

            if (!result.Complete)
            {
                result.Issues.Insert(0, "This review may have been updated after it was sent for signature as a result the following issue(s) need to be addressed before actioning review.");
            }

            return result;
        }
        public bool CanPlanBeTransferred(int reviewId)
        {
            DTO.ReviewObjective objective = GetReviewObjective(reviewId);
            if (objective == null) return false;

            IEnumerable<DTO.ReviewKeyPerformanceArea> kpas = GetKpas(reviewId);

            if (!kpas.Any()) return false;

            return true;

        }
        public EmployeeWithPlanResult DoEmployeesHaveAPlanCreatedForPeriod(int periodId, List<string> serviceNumbers)
        {
            var employeeWithPlanResult = new DTO.EmployeeWithPlanResult
            {
                Exist = false
            };

            IEnumerable<string> serviceNumbersWithPlansCreatedAlready = _reviewRepository.Queryable()
               .Where(x => serviceNumbers.Contains(x.ServiceNumber) && x.ReviewPeriodId == periodId)
               .Select(x => x.ServiceNumber);

            IEnumerable<DTO.Employee> employeesWithPlans = _employeeRepository.GetByServiceNumber(serviceNumbersWithPlansCreatedAlready.ToList()).Select(employee => new Employee
            {
                ServiceNumber = employee.ServiceNumber,
                FirstName = employee.FirstName,
                Surname = employee.Surname,
                Designation = employee.Designation,
                Department = employee.Department,
                TaskGrade = employee.TaskGrade,
                ManagerServiceNumber = employee.ManagerServiceNumber,
                DateEngaged = employee.DateEngaged,
                Email = employee.Email,
                IsManager = employee.IsManager ?? false
            });

            if (employeesWithPlans.Any())
            {
                employeeWithPlanResult.Exist = true;
                employeeWithPlanResult.EmployeeNames = employeesWithPlans.Select(s => s.FirstName + " " + s.Surname).ToList();
            }

            return employeeWithPlanResult;
        }
        public async Task TransferPlanAsync(TransferPlanRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            BE.Review review = _reviewRepository.GetReview(request.ReviewId, true);
            if (review == null) throw new BusinessRuleViolation("Invalid review.");
            if (string.IsNullOrWhiteSpace(request.ManagerServiceNumber)) throw new BusinessRuleViolation("The line manager / supervisor service number is required.");
            if (!request.ServiceNumbers.Any()) throw new BusinessRuleViolation("There are no employees to transfer plans to.");
            if (request.ServiceNumbers.Any(x => x == request.AddedByServiceNumber)) throw new BusinessRuleViolation("You cannot transfer plan to yourself.");
            BE.ReviewPeriod activePeriod = _periodRepository.Queryable().FirstOrDefault(p => p.Active && p.ReviewPeriodId == request.ReviewPeriodId);
            if (activePeriod == null) throw new BusinessRuleViolation("There is no active financial year.");
            EmployeeWithPlanResult result = DoEmployeesHaveAPlanCreatedForPeriod(activePeriod.ReviewPeriodId, request.ServiceNumbers);
            if (result.Exist) throw new BusinessRuleViolation($"The following employees already have plans for the selected financial year: {string.Join(", ", result.EmployeeNames)}");
            List<DrlEmployee> employeesForPlanCreation = _employeeRepository.Queryable().Where(x => request.ServiceNumbers.Contains(x.ServiceNumber)).ToList();
            if (activePeriod.PlanCreationStartDate > DateTime.Today || activePeriod.PlanCreationEndDate < DateTime.Today)
            {
                if (employeesForPlanCreation.Any(e => e.DateEngaged < activePeriod.PlanCreationEndDate))
                {
                    IEnumerable<BE.ReviewException> planCreationExceptions = _reviewExceptionRepository.GetExceptions(request.ManagerServiceNumber, ReviewExceptionTypeEnum.Allowplancreationexistingemployee, activePeriod.ReviewPeriodId);
                    if (!planCreationExceptions.Any()) throw new BusinessRuleViolation("Plan creation period closed for employees that joined before the end date of plan creation period for the current financial year.");
                }
            }
            var employeesWithManagers = employeesForPlanCreation
              .Select(s => new BE.TransferPlan
              {
                  ServiceNumber = s.ServiceNumber,
                  ManagerServiceNumber = request.ManagerServiceNumber
              }).ToList();
            await _reviewRepository.TransferReviewAsync(request.ReviewId, request.ReviewPeriodId, request.AddedByServiceNumber, employeesWithManagers);
        }

        public async Task CopyPlanAsync(CopyPlanRequest request, string addedByServiceNumber)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(addedByServiceNumber)) throw new ArgumentNullException(nameof(addedByServiceNumber));
            BE.Review review = _reviewRepository.GetReview(request.ReviewId, false);
            if (review == null) throw new BusinessRuleViolation("Plan not found.");
            BE.ReviewPeriod activePeriod = _periodRepository.Queryable().FirstOrDefault(p => p.Active && p.ReviewPeriodId == request.ReviewPeriodId);
            if (activePeriod == null) throw new BusinessRuleViolation("The selected finacial year could not be found.");
            if (!activePeriod.Active) throw new BusinessRuleViolation("The selected finacial year is not open.");           
            DrlEmployee employee = _employeeRepository.Queryable().FirstOrDefault(x => x.ServiceNumber == request.ServiceNumber);
            if (employee == null) throw new BusinessRuleViolation("The selected employee could not be found.");
            DrlEmployee manager = _employeeRepository.Queryable().FirstOrDefault(x => x.ServiceNumber == request.ManagerServiceNumber);
            if (manager == null) throw new BusinessRuleViolation("The manager or supervisor could not be found.");
            if (manager.IsManager == null || !manager.IsManager.Value) throw new BusinessRuleViolation("Employee plan should only be assigned to a person who is a manager or supervisor.");
            DrlEmployee employeeUser = _employeeRepository.Queryable().FirstOrDefault(x => x.ServiceNumber == addedByServiceNumber);
            if (employeeUser == null) throw new BusinessRuleViolation("The system user could not be found.");
            if (employeeUser.IsManager == null || !employeeUser.IsManager.Value)
            {
                IEnumerable<DTO.Employee> delegators = _employeeService.GetMyDelegators(employeeUser.ServiceNumber, (int)ReviewDelegationTypeEnum.Copyplan);
                if (!delegators.Any(d => d.ServiceNumber == manager.ServiceNumber)) throw new BusinessRuleViolation($"You are not authorized to copy plan. Please ask {manager.FirstName} {manager.Surname} to delegate this functionality to you.");
            }
            EmployeeWithPlanResult result = DoEmployeesHaveAPlanCreatedForPeriod(activePeriod.ReviewPeriodId, new List<string> { request.ServiceNumber });
            if (result.Exist) throw new BusinessRuleViolation($"{employee.FirstName } {employee.Surname} already has a plan for {activePeriod.Period} financial year.");
            if (string.Compare(request.ServiceNumber, request.ManagerServiceNumber, StringComparison.OrdinalIgnoreCase) == 0) throw new BusinessRuleViolation("The selected employee cannot be the line manager or supervisor for his/her plan.");
            if (activePeriod.PlanCreationStartDate > DateTime.Today || activePeriod.PlanCreationEndDate < DateTime.Today)
            {
                IEnumerable<BE.ReviewException> planCreationExceptions = _reviewExceptionRepository.GetExceptions(manager.ServiceNumber, ReviewExceptionTypeEnum.Allowplancreationexistingemployee, activePeriod.ReviewPeriodId);
                if (!planCreationExceptions.Any()) throw new BusinessRuleViolation($"Plan creation period closed for financial year. {activePeriod.Period}");
            }
            await _reviewRepository.CopyPlanAsync(request.ReviewId, request.ReviewPeriodId, employee.ServiceNumber, request.ManagerServiceNumber, addedByServiceNumber);
        }

        public async Task TransferPlanToManagerAsync(TransferPlanToManager transferPlanToManager)
        {
            BE.Review review = _reviewRepository.GetReview(transferPlanToManager.ReviewId, false);
            if (review == null) throw new BusinessRuleViolation("Review could not be found.");
            BE.Drl.DrlEmployee newManager = _employeeRepository.GetByServiceNumber(transferPlanToManager.ManagerServiceNumber);
            if (newManager == null) throw new BusinessRuleViolation("Manager does not exists.");
            if (!newManager.IsManager.HasValue || newManager.IsManager.Value == false) throw new BusinessRuleViolation("Person entered as manager is not a manager.");
            if (!_securityService.IsAdministrator(transferPlanToManager.TransferedBy))
            {
                BE.Drl.DrlEmployee managerAssigning = _employeeRepository.GetByServiceNumber(transferPlanToManager.AssigningManagerServiceNumber);
                if (managerAssigning == null) throw new BusinessRuleViolation("The manager / supervisor assigning the plan could not be found.");
                if(managerAssigning.IsManager == null || !managerAssigning.IsManager.Value)
                {
                    IEnumerable<DTO.Employee> delegators = _employeeService.GetMyDelegators(transferPlanToManager.TransferedBy, (int)ReviewDelegationTypeEnum.Assignplan);
                    if (!delegators.Any(d => d.ServiceNumber == managerAssigning.ServiceNumber)) throw new BusinessRuleViolation($"You are not authorized to assign plan. Please ask {managerAssigning.FirstName} {managerAssigning.Surname} to delegate this functionality to you.");
                }                
            }
            review.ManagerServiceNumber = transferPlanToManager.ManagerServiceNumber;
            review.AddedByServiceNumber = transferPlanToManager.TransferedBy;
            _reviewRepository.Update(review);
            List<BE.Review> lockedReviews = _reviewRepository.Queryable().Where(r => r.ReviewPeriodId == review.ReviewPeriodId && r.IsLocked && r.ServiceNumber == review.ServiceNumber).ToList();
            lockedReviews.ForEach(lockedReview =>
            {
                lockedReview.ManagerServiceNumber = transferPlanToManager.ManagerServiceNumber;
                lockedReview.AddedByServiceNumber = transferPlanToManager.TransferedBy;
                _reviewRepository.Update(lockedReview);
            });
            await _epmUnitOfWork.SaveChangesAsync();
            await AlertManagerOfPlanTransferAsync(review);
        }
        private async Task AlertManagerOfPlanTransferAsync(BE.Review review)
        {
            EmailDetails emailDetails = GetEmailDetails(review);
            if (!Helper.ValidEmail(emailDetails.Manager.Email)) return;

            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Manager.Email },
                    From = _fromEmail,
                    Subject = String.Format(NotificationMessage.PlanTransferSubject),
                    Body = String.Format(NotificationMessage.PlanTransferBody
                , Helper.ToPascalCase(emailDetails.Manager.FirstName)
                , Helper.ToPascalCase(emailDetails.Manager.Surname)
                , Helper.ToPascalCase(emailDetails.Employee.FirstName)
                , Helper.ToPascalCase(emailDetails.Employee.Surname)
                , emailDetails.Period.Period)
                }
            };

            await _mailerService.SendAsync(mailDto);
        }
        public bool ActionApproved(int reviewId, DTO.ReviewStageEnum reviewStage, ReviewActionEnum reviewAction)
        {
            if (reviewStage == ReviewStageEnum.None) throw new ArgumentException("Invalid review stage.");
            BE.Review review = _reviewRepository.Find(reviewId);
            if (review == null) return false;
            switch (reviewStage)
            {
                case ReviewStageEnum.PlanCreation:
                    if (review.ReviewStatusId <= ReviewStatusEnum.Pendingapproval) return true;
                    break;
                case ReviewStageEnum.Midterm:
                    if (review.ReviewStatusId > ReviewStatusEnum.Pendingapproval && review.ReviewStatusId <= ReviewStatusEnum.Pendingmidtermsignature) return true;
                    break;
                case ReviewStageEnum.Final:
                    if (reviewAction == ReviewActionEnum.ModerationAllowed)
                    {
                        if (review.ReviewStatusId == ReviewStatusEnum.Pendingmoderationsignature) return true;
                        if (review.ReviewStatusId > ReviewStatusEnum.Pendingfinalsignature && review.ReviewStatusId <= ReviewStatusEnum.Pendingmanagermoderationsignature) return true;
                    }
                    if (review.ReviewStatusId > ReviewStatusEnum.Pendingmidtermsignature && review.ReviewStatusId <= ReviewStatusEnum.Pendingfinalsignature) return true;
                    break;
                default:
                    if (review.ReviewStatusId > ReviewStatusEnum.Pendingfinalsignature && review.ReviewStatusId <= ReviewStatusEnum.Pendingmanagermoderationsignature) return true;
                    break;
            }

            return false;
        }
    }
}
