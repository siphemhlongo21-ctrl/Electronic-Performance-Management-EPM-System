using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE.Interfaces;
using IMU.EPM.System.Data.Repositories;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Service.Contracts;
namespace IMU.EPM.System.Service
{
    public class ReviewService : IReviewService
    {
        private readonly IEpmRepositoryAsync<BE.ReviewPeriod> _periodRepository;
        private readonly IEpmRepositoryAsync<BE.Review> _reviewRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewFile> _fileRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewKeyPerformanceArea> _kpaRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewIndicator> _kpiRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewObjective> _reviewObjectiveRepository;
        private readonly IEpmRepositoryAsync<BE.Competency> _competencyRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewLearningPlan> _learningPlanRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewApproval> _approvalRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewDelegation> _delegationRepository;
        private readonly IEpmRepositoryAsync<BE.ReviewException> _reviewExceptionRepository;
        private readonly IDrlRepositoryAsync<BE.Drl.DrlEmployee> _employeeRepository;
        private readonly IEmployeeService _employeeService;
        private readonly MailerService _mailerService;
        private readonly string _epmBaseUrl;
        private readonly IUnitOfWorkEpmAsync _epmUnitOfWork;
        public ReviewService(IEpmRepositoryAsync<BE.ReviewFile> fileRepository
          , IEpmRepositoryAsync<BE.ReviewKeyPerformanceArea> kpaRepository
          , IEpmRepositoryAsync<BE.Review> reviewRepository
          , IEpmRepositoryAsync<BE.ReviewIndicator> kpiRepository
          , IEpmRepositoryAsync<BE.ReviewObjective> reviewObjectiveRepository
          , IEpmRepositoryAsync<BE.Competency> competencyRepository
          , IEpmRepositoryAsync<BE.ReviewLearningPlan> learningPlanRepository
          , IEpmRepositoryAsync<BE.ReviewApproval> approvalRepository
          , IEpmRepositoryAsync<BE.ReviewDelegation> delegationRepository
          , IEpmRepositoryAsync<BE.ReviewPeriod> periodRepository
          , IEpmRepositoryAsync<BE.ReviewException> reviewExceptionRepository
          , IDrlRepositoryAsync<BE.Drl.DrlEmployee> employeeRepository
          , IEmployeeService employeeService
          , MailerService mailerService
          , IUnitOfWorkEpmAsync epmUnitOfWork)
        {
            _fileRepository = fileRepository;
            _kpaRepository = kpaRepository;
            _reviewRepository = reviewRepository;
            _kpiRepository = kpiRepository;
            _reviewObjectiveRepository = reviewObjectiveRepository;
            _competencyRepository = competencyRepository;
            _learningPlanRepository = learningPlanRepository;
            _approvalRepository = approvalRepository;
            _delegationRepository = delegationRepository;
            _reviewExceptionRepository = reviewExceptionRepository;
            _periodRepository = periodRepository;
            _epmUnitOfWork = epmUnitOfWork;
            _mailerService = mailerService;
            _employeeRepository = employeeRepository;
            _employeeService = employeeService;
            _epmBaseUrl = ConfigurationManager.AppSettings["EpmClientBaseUrl"];
        }

        public void UploadFile(DTO.ReviewFile file)
        {
            var reviewFile = new BE.ReviewFile
            {
                ReviewFileId = file.ReviewFileId,
                ReviewId = file.ReviewId,
                FileName = file.FileName,
                Title = file.Title,
                AddedBy = file.AddedBy,
                DateAdded = DateTime.Now,
                ReviewFileTypeId = (ReviewFileTypeEnum)file.ReviewFileTypeId
            };

            if (!reviewFile.IsValid) throw new BusinessRuleViolation(reviewFile.Errors);

            string sharePointLink = "";
            SPFiles.UploadFile(file, out sharePointLink);
            reviewFile.SharepointLink = sharePointLink;
            _fileRepository.Insert(reviewFile);
            _epmUnitOfWork.SaveChanges();
            file.ReviewFileId = reviewFile.ReviewFileId;
        }

        public void DeleteFile(int reviewFileId)
        {
            BE.ReviewFile file = _fileRepository.Find(reviewFileId);
            if (file == null) return;

            SPFiles.DeleteFile(file.SharepointLink);
            _fileRepository.Delete(reviewFileId);
            _epmUnitOfWork.SaveChanges();
        }

        public IEnumerable<DTO.ReviewFile> GetReviewFiles(int reviewId, int reviewFileTypeId)
        {
            return _fileRepository.Queryable()
              .Where(f => f.ReviewId == reviewId && f.ReviewFileTypeId == (ReviewFileTypeEnum)reviewFileTypeId)
              .AsEnumerable()
              .Select(file => new DTO.ReviewFile
              {
                  ReviewFileId = file.ReviewFileId,
                  ReviewId = file.ReviewId,
                  Title = file.Title,
                  AddedBy = file.AddedBy,
                  DateAdded = file.DateAdded,
                  ReviewFileTypeId = (int)file.ReviewFileTypeId,
                  FileBase64 = file.SharepointLink,
                  FileName = file.FileName
              });
        }
        public IEnumerable<DTO.ReviewFile> GetReviewFiles(int reviewId)
        {
            return _fileRepository.Queryable()
              .Where(f => f.ReviewId == reviewId)
              .AsEnumerable()
              .Select(file => new DTO.ReviewFile
              {
                  ReviewFileId = file.ReviewFileId,
                  ReviewId = file.ReviewId,
                  Title = file.Title,
                  AddedBy = file.AddedBy,
                  DateAdded = file.DateAdded,
                  ReviewFileTypeId = (int)file.ReviewFileTypeId,
                  FileBase64 = file.SharepointLink,
                  FileName = file.FileName
              });
        }

        public Task UpdateKpasAsync(IEnumerable<DTO.ReviewKeyPerformanceArea> kpas, string userServiceNumber)
        {
            if (kpas.Where(k => k.Weighting.HasValue).Sum(k => k.Weighting.Value) > 100) throw new BusinessRuleViolation("The total KPA weighting should not be more than 100.");
            List<BE.ReviewKeyPerformanceArea> reviewKpas = kpas.Select(kpa => new BE.ReviewKeyPerformanceArea
            {
                ReviewKeyPerformanceAreaId = kpa.ReviewKeyPerformanceAreaId,
                KeyPerformanceArea = kpa.KeyPerformanceArea,
                Weighting = kpa.Weighting,
                ReviewId = kpa.ReviewId,
                ManagerComment = kpa.ManagerComment,
                ModeratorComment = kpa.ModeratorComment,
                AddedByServiceNumber = userServiceNumber,
                DateAdded = DateTime.Now,
                ReviewIndicators = kpa.ReviewIndicators.Select(kpi => new BE.ReviewIndicator
                {
                    ReviewIndicatorId = kpi.ReviewIndicatorId,
                    Weighting = kpi.Weighting,
                    Indicator = kpi.Indicator,
                    MidTermScore = kpi.MidTermScore,
                    FinalScore = kpi.FinalScore,
                    AddedByServiceNumber = userServiceNumber,
                    DateAdded = DateTime.Now,
                    ReviewKeyPerformanceAreaId = kpi.ReviewKeyPerformanceAreaId
                }).ToList()
            }).ToList();
            reviewKpas.ForEach(kpa =>
            {
                foreach (var kpi in kpa.ReviewIndicators)
                {
                    if (kpi.MidTermScore.HasValue && kpa.Weighting.HasValue)
                    {
                        kpi.MidTermWeightedScore = Scoring.CalculateScore(kpi.MidTermScore.Value, kpa.Weighting.Value, kpi.Weighting);
                    }
                    if (kpi.FinalScore.HasValue && kpa.Weighting.HasValue)
                    {
                        kpi.FinalWeightedScore = Scoring.CalculateScore(kpi.FinalScore.Value, kpa.Weighting.Value, kpi.Weighting);
                    }
                }
                _kpiRepository.Update(kpa.ReviewIndicators);
            });
            if (reviewKpas.Any(k => !k.IsValid)) throw new BusinessRuleViolation("Invalid key performance areas.");
            if (reviewKpas.Where(k => k.Weighting.HasValue).Sum(k => k.Weighting.Value) > 100) throw new BusinessRuleViolation("The total KPA weighting should not be more than 100.");
            _kpaRepository.Update(reviewKpas);
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }

        public Task UpdateKpisAsync(IEnumerable<DTO.ReviewIndicator> kpis)
        {
            List<BE.ReviewIndicator> indicators = kpis.Select(kpi => new BE.ReviewIndicator
            {
                ReviewIndicatorId = kpi.ReviewIndicatorId,
                Weighting = kpi.Weighting,
                Indicator = kpi.Indicator,
                MidTermScore = kpi.MidTermScore,
                FinalScore = kpi.FinalScore,
                AddedByServiceNumber = kpi.AddedByServiceNumber,
                DateAdded = DateTime.Now,
                ReviewKeyPerformanceAreaId = kpi.ReviewKeyPerformanceAreaId
            })
              .ToList();

            if (indicators.Any(k => !k.IsValid)) throw new BusinessRuleViolation("Invalid key performance areas");
            int totalWeightings = indicators.Sum(k => k.Weighting);
            if (totalWeightings > 100) throw new BusinessRuleViolation("Total weightings should equal 100");

            indicators.ForEach(kpi =>
            {
                BE.ReviewKeyPerformanceArea kpa = _kpaRepository.Find(kpi.ReviewKeyPerformanceAreaId);
                if (kpa == null) throw new BusinessRuleViolation($"Could not find KPA associated with KPI: ${kpi.ReviewIndicatorId}");
                if (kpi.MidTermScore.HasValue && kpa.Weighting.HasValue)
                {
                    kpi.MidTermWeightedScore = Scoring.CalculateScore(kpi.MidTermScore.Value, kpa.Weighting.Value, kpi.Weighting);
                }
                if (kpi.FinalScore.HasValue && kpa.Weighting.HasValue)
                {
                    kpi.FinalWeightedScore = Scoring.CalculateScore(kpi.FinalScore.Value, kpa.Weighting.Value, kpi.Weighting);
                }
            });
            _kpiRepository.Update(indicators);
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }

        public Task UpdateFinalKpasAsync(IEnumerable<DTO.ReviewKeyPerformanceArea> kpas)
        {
            int reviewId = kpas.FirstOrDefault().ReviewId;


            BE.Review review = _reviewRepository.Find(reviewId);
            if (review == null) throw new BusinessRuleViolation("Plan may have been deleted or does not exist");

            if (review.IsLocked) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");

            List<BE.ReviewKeyPerformanceArea> reviewKpas = kpas.Select(kpa => new BE.ReviewKeyPerformanceArea
            {
                ReviewKeyPerformanceAreaId = kpa.ReviewKeyPerformanceAreaId,
                KeyPerformanceArea = kpa.KeyPerformanceArea,
                ReviewId = kpa.ReviewId,
                ManagerComment = kpa.ManagerComment,
                ModeratorComment = kpa.ModeratorComment,
                AddedByServiceNumber = kpa.AddedByServiceNumber,
                DateAdded = DateTime.Now
            }).ToList();

            if (reviewKpas.Any(k => !k.IsValid)) throw new BusinessRuleViolation("Invalid key performance areas.");
            if (reviewKpas.Where(k => k.Weighting.HasValue).Sum(k => k.Weighting.Value) > 100) throw new BusinessRuleViolation("The total KPA weighting should not be more than 100.");
            _kpaRepository.Update(reviewKpas);
            return Task.FromResult(_epmUnitOfWork.SaveChanges());
        }
        public async Task SendPlanForEmployeeSignatureAsync(int reviewId, DTO.ReviewTypeEnum reviewType)
        {
            BE.Review review = _reviewRepository.Find(reviewId);
            if (review == null) throw new BusinessRuleViolation("Plan may have been deleted or does not exist.");
            DrlEmployee employee = _employeeRepository.GetByServiceNumber(review.ServiceNumber);
            if (employee == null) throw new BusinessRuleViolation("Employee not found on DRL.");

            if (reviewType != ReviewTypeEnum.Moderation)
            {
                if (!Helper.ValidEmail(employee.Email)) throw new BusinessRuleViolation("Employee does not have a valid email.");
            }

            if (review.IsLocked) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");

            if (reviewType == ReviewTypeEnum.MidtermReview)
            {
                if (review.ReviewStatusId < ReviewStatusEnum.Pendingmidtermreview) throw new BusinessRuleViolation("Plan creation not yet approved.");
                if (review.ReviewStatusId > ReviewStatusEnum.Pendingmidtermsignature) throw new BusinessRuleViolation("Midterm review is already approved.");
                DTO.PlanCompleteResult result = IsMidTermReviewComplete(review.ReviewId);
                if (!result.Complete) throw new BusinessRuleViolation(result.Issues);
                review.ReviewStatusId = ReviewStatusEnum.Pendingmidtermsignature;
            }

            if (reviewType == ReviewTypeEnum.FinalReview)
            {
                if (review.ReviewStatusId < ReviewStatusEnum.Pendingfinalreview) throw new BusinessRuleViolation("Midterm review is not yet approved.");
                if (review.ReviewStatusId != ReviewStatusEnum.Pendingmoderationsignature)
                {
                    if (review.ReviewStatusId > ReviewStatusEnum.Pendingfinalsignature) throw new BusinessRuleViolation("Final review is already approved.");
                    DTO.PlanCompleteResult result = IsFinalReviewComplete(review.ReviewId);
                    if (!result.Complete) throw new BusinessRuleViolation(result.Issues);
                    review.ReviewStatusId = ReviewStatusEnum.Pendingfinalsignature;
                }
                else
                {
                    DTO.PlanCompleteResult result = IsFinalReviewComplete(review.ReviewId);
                    if (!result.Complete) throw new BusinessRuleViolation(result.Issues);
                }

            }

            if (reviewType == ReviewTypeEnum.Moderation)
            {
                if (review.ReviewStatusId < ReviewStatusEnum.Pendingmoderation) throw new BusinessRuleViolation("Final review is not yet approved.");
                if (review.ReviewStatusId > ReviewStatusEnum.Pendingmanagermoderationsignature) throw new BusinessRuleViolation("This review has already been completed.");
                DTO.PlanCompleteResult result = IsModerationComplete(review.ReviewId);
                if (!result.Complete) throw new BusinessRuleViolation(result.Issues);
                review.ReviewStatusId = ReviewStatusEnum.Pendingmanagermoderationsignature;
            }

            _reviewRepository.Update(review);
            await _epmUnitOfWork.SaveChangesAsync();

            if (reviewType == ReviewTypeEnum.Moderation)
            {
                await SendModerationReviewSignOffEmailToManagerAsync(review);
            }
            else
            {
                await SendReviewSignatureRequestEmailAsync(review, reviewType);
            }
        }

        private async Task SendReviewSignatureRequestEmailAsync(BE.Review review, DTO.ReviewTypeEnum reviewType)
        {
            EmailDetails emailDetails = GetEmailDetails(review);
            var body = reviewType == ReviewTypeEnum.MidtermReview ? "midterm amendments" : "final review";
            var subject = reviewType == ReviewTypeEnum.MidtermReview ? "Midterm Amendments" : "Final Review";
            if (reviewType == ReviewTypeEnum.FinalReview && review.ReviewStatusId == ReviewStatusEnum.Pendingmoderationsignature)
            {
                body = "moderation";
                subject = "Moderation";
                reviewType = ReviewTypeEnum.Moderation;
            }

            var signatureLink = _epmBaseUrl + $"review/{review.ReviewId}/signoff/{(int)reviewType}";

            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Employee.Email },
                    From = emailDetails.Manager.Email,
                    Subject = String.Format(NotificationMessage.ReviewSignatureRequestSubject
                , emailDetails.Period.Period
                , subject),
                    Body = String.Format(NotificationMessage.ReviewSignatureRequestBody
                , Helper.ToPascalCase(emailDetails.Employee.FirstName)
                , Helper.ToPascalCase(emailDetails.Employee.Surname)
                , body
                , signatureLink
                , Helper.ToPascalCase(emailDetails.Manager.FirstName)
                , Helper.ToPascalCase(emailDetails.Manager.Surname))
                }
            };

            await _mailerService.SendAsync(mailDto);
        }

        public async Task ManagerModerationSignOffAsync(DTO.ModerationApproval approval)
        {
            BE.Review review = _reviewRepository.Queryable().FirstOrDefault(r => r.ReviewId == approval.ReviewId);
            if (review == null) throw new BusinessRuleViolation("Invalid review.");

            if (review.ReviewStatusId != ReviewStatusEnum.Pendingmanagermoderationsignature) throw new BusinessRuleViolation("You cannot approve this review at this stage.");
            review.ReviewStatusId = ReviewStatusEnum.Pendingmoderationsignature;
            review.AddedByServiceNumber = approval.ApproverServiceNumber;
            _reviewRepository.Update(review);
            await _epmUnitOfWork.SaveChangesAsync();

            DrlEmployee employee = _employeeRepository.GetByServiceNumber(review.ServiceNumber);
            if (employee == null) return;
            if (Helper.ValidEmail(employee.Email))
            {
                await SendReviewSignatureRequestEmailAsync(review, ReviewTypeEnum.FinalReview);
            }
        }
        public async Task SignOffReviewAsync(DTO.Approval approval)
        {
            if (approval == null) throw new ArgumentNullException(nameof(approval));
            if (String.IsNullOrWhiteSpace(approval.ServiceNumber)) throw new BusinessRuleViolation("Service number of signatory is required.");
            BE.Review review = _reviewRepository.Find(approval.ReviewId);
            if (review == null) throw new BusinessRuleViolation("Plan may have been deleted or does not exist");
            if (review.IsLocked) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");
            ReviewStatusEnum reviewStatus = review.ReviewStatusId;
            SetupReviewForSignOff(review);
            var reviewApproval = new BE.ReviewApproval
            {
                ReviewId = approval.ReviewId,
                ReviewStatusId = review.ReviewStatusId,
                Approved = true,
                DateOfApproval = DateTime.Now,
                ApproverServiceNumber = approval.ServiceNumber
            };
            if (!reviewApproval.IsValid) throw new BusinessRuleViolation(reviewApproval.Errors);
            _reviewRepository.Update(review);
            _approvalRepository.Insert(reviewApproval);
            await _epmUnitOfWork.SaveChangesAsync();
            try
            {
                await ClonePlanAsync(review.ReviewId);                
            }
            catch (Exception)
            {
                _approvalRepository.Delete(reviewApproval);
                review.ReviewStatusId = reviewStatus;
                _reviewRepository.Update(review);
                await _epmUnitOfWork.SaveChangesAsync();
                throw;
            }
            await SendSignOffMail(review);
        }

        private void SetupReviewForSignOff(BE.Review review)
        {
            var reviewType = ReviewTypeEnum.MidtermReview;

            if (review.ReviewStatusId > ReviewStatusEnum.Pendingmidtermsignature && review.ReviewStatusId < ReviewStatusEnum.Pendingmoderation)
            {
                reviewType = ReviewTypeEnum.FinalReview;
            }

            if (review.ReviewStatusId >= ReviewStatusEnum.Pendingmoderation)
            {
                reviewType = ReviewTypeEnum.Moderation;
            }

            if (reviewType == ReviewTypeEnum.MidtermReview)
            {
                DTO.PlanCompleteResult result = IsMidTermReviewComplete(review.ReviewId);
                if (!result.Complete) throw new BusinessRuleViolation(result.Issues);
                review.ReviewStatusId = ReviewStatusEnum.Pendingfinalreview;
            }

            if (reviewType == ReviewTypeEnum.FinalReview)
            {
                DTO.PlanCompleteResult result = IsFinalReviewComplete(review.ReviewId);
                if (!result.Complete) throw new BusinessRuleViolation(result.Issues);
                review.ReviewStatusId = ReviewStatusEnum.Pendingmoderation;
            }

            if (reviewType == ReviewTypeEnum.Moderation)
            {
                DTO.PlanCompleteResult result = IsModerationComplete(review.ReviewId);
                if (!result.Complete) throw new BusinessRuleViolation(result.Issues);
                review.ReviewStatusId = ReviewStatusEnum.Complete;
            }

            review.IsLocked = false;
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
        private async Task SendSignOffMail(BE.Review review)
        {
            if (review.ReviewStatusId == ReviewStatusEnum.Pendingfinalreview)
            {
                await SendMidtermReviewSignOffEmailAsync(review);
            }
            else if (review.ReviewStatusId == ReviewStatusEnum.Pendingmoderation)
            {
                await SendFinalReviewSignOffEmailAsync(review);
                await SendReviewModerationRequestlEmailAsync(review);
            }
            else if (review.ReviewStatusId == ReviewStatusEnum.Complete)
            {
                await SendCompleteReviewSignOffEmailAsync(review);
            }
        }
        private async Task SendMidtermReviewSignOffEmailAsync(BE.Review review)
        {
            EmailDetails emailDetails = GetEmailDetails(review);

            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Manager.Email },
                    From = emailDetails.Employee.Email,
                    Subject = String.Format(NotificationMessage.MidtermReviewApprovalSubject
               , emailDetails.Period.Period),
                    Body = String.Format(NotificationMessage.MidtermReviewApprovalBody
               , Helper.ToPascalCase(emailDetails.Manager.FirstName)
               , Helper.ToPascalCase(emailDetails.Manager.Surname)
               , emailDetails.Period.Period
               , Helper.ToPascalCase(emailDetails.Employee.FirstName)
               , Helper.ToPascalCase(emailDetails.Employee.Surname)
               )
                }
            };

            await _mailerService.SendAsync(mailDto);
        }
        private async Task SendFinalReviewSignOffEmailAsync(BE.Review review)
        {
            EmailDetails emailDetails = GetEmailDetails(review);

            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Manager.Email },
                    From = emailDetails.Employee.Email,
                    Subject = String.Format(NotificationMessage.FinalReviewApprovalSubject
               , emailDetails.Period.Period),
                    Body = String.Format(NotificationMessage.FinalReviewApprovalBody
               , Helper.ToPascalCase(emailDetails.Manager.FirstName)
               , Helper.ToPascalCase(emailDetails.Manager.Surname)
               , emailDetails.Period.Period
               , Helper.ToPascalCase(emailDetails.Employee.FirstName)
               , Helper.ToPascalCase(emailDetails.Employee.Surname)
               )
                }
            };

            await _mailerService.SendAsync(mailDto);
        }
        private async Task SendModerationReviewSignOffEmailToManagerAsync(BE.Review review)
        {
            DrlEmployee moderator = _employeeRepository.Queryable().FirstOrDefault(e => e.ServiceNumber == review.ModeratorServiceNumber);
            DrlEmployee mananger = _employeeRepository.Queryable().FirstOrDefault(e => e.ServiceNumber == review.ManagerServiceNumber);
            DrlEmployee employee = _employeeRepository.Queryable().FirstOrDefault(e => e.ServiceNumber == review.ServiceNumber);
            BE.ReviewPeriod period = _periodRepository.Find(review.ReviewPeriodId);

            var reviewLink = _epmBaseUrl + $"review/{review.ReviewId}/final";
            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { mananger.Email },
                    From = moderator.Email,
                    Subject = String.Format(NotificationMessage.ModerationReviewSignOffSubject
               , period.Period),
                    Body = String.Format(NotificationMessage.ModerationReviewSignOfBody
               , Helper.ToPascalCase(mananger.FirstName)
               , Helper.ToPascalCase(mananger.Surname)
               , Helper.ToPascalCase(employee.FirstName)
               , Helper.ToPascalCase(employee.Surname)
               , period.Period
               , reviewLink
               , Helper.ToPascalCase(moderator.FirstName)
               , Helper.ToPascalCase(moderator.Surname)
               )
                }
            };

            await _mailerService.SendAsync(mailDto);
        }

        private async Task SendModerationCompleteReviewSignOffRequestAsync(BE.Review review)
        {
            EmailDetails emailDetails = GetEmailDetails(review);
            var moderationAcceptanceUrl = _epmBaseUrl + $"signoff/{review.ReviewId}/{(int)ReviewTypeEnum.Moderation}";
            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Employee.Email },
                    From = emailDetails.Manager.Email,
                    Subject = String.Format(NotificationMessage.ModerationCompleteSignatureRequestSubject
               , emailDetails.Period.Period),
                    Body = String.Format(NotificationMessage.ModerationCompleteSignatureRequestBody
                , Helper.ToPascalCase(emailDetails.Employee.FirstName)
               , Helper.ToPascalCase(emailDetails.Employee.Surname)
               , emailDetails.Period.Period
               , moderationAcceptanceUrl
               , Helper.ToPascalCase(emailDetails.Manager.FirstName)
               , Helper.ToPascalCase(emailDetails.Manager.Surname)
               )
                }
            };

            await _mailerService.SendAsync(mailDto);
        }

        private async Task SendCompleteReviewSignOffEmailAsync(BE.Review review)
        {
            EmailDetails emailDetails = GetEmailDetails(review);

            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Manager.Email },
                    From = emailDetails.Employee.Email,
                    Subject = String.Format(NotificationMessage.CompleteReviewSignatureSignOffSubject
               , emailDetails.Period.Period),
                    Body = String.Format(NotificationMessage.CompleteReviewSignatureSignOffBody
               , Helper.ToPascalCase(emailDetails.Manager.FirstName)
               , Helper.ToPascalCase(emailDetails.Manager.Surname)
               , emailDetails.Period.Period
               , Helper.ToPascalCase(emailDetails.Employee.FirstName)
               , Helper.ToPascalCase(emailDetails.Employee.Surname)
               )
                }
            };

            await _mailerService.SendAsync(mailDto);
        }
        private async Task ClonePlanAsync(int oldReviewId)
        {
            try
            {
                await _reviewRepository.CloneReviewAsync(oldReviewId, 0);
            }
            catch
            {
                throw new BusinessRuleViolation("Could not clone the plan. There was an issue cloning the plan.");
            }
        }
        public async Task RejectReviewAsync(DTO.ReviewApproval approval)
        {
            if (approval == null) throw new ArgumentNullException(nameof(approval));

            BE.Review review = _reviewRepository.Find(approval.ReviewId);
            if (review == null) throw new BusinessRuleViolation("Plan may have been deleted or does not exist");

            if (review.IsLocked) throw new BusinessRuleViolation("You cannot make changes to a locked plan.");

            if (approval.ReviewStatusId != (int)review.ReviewStatusId) throw new BusinessRuleViolation("The review may have been updated already. Please refresh your view.");

            var reviewApproval = new BE.ReviewApproval
            {
                ReviewApprovalId = approval.ReviewApprovalId,
                ReviewId = approval.ReviewId,
                ReviewStatusId = review.ReviewStatusId,
                Approved = approval.Approved,
                DateOfApproval = DateTime.Now,
                ApproverServiceNumber = approval.ApproverServiceNumber,
                Comment = approval.Comment
            };

            if (!reviewApproval.IsValid) throw new BusinessRuleViolation(reviewApproval.Errors);

            if (String.IsNullOrEmpty(reviewApproval.Comment)) throw new BusinessRuleViolation("Comment is required when you reject review.");

            _approvalRepository.Insert(reviewApproval);
            _epmUnitOfWork.SaveChanges();

            ReviewTypeEnum reviewType = ReviewTypeEnum.MidtermReview;

            if (review.ReviewStatusId > ReviewStatusEnum.Pendingmidtermsignature && review.ReviewStatusId < ReviewStatusEnum.Pendingmoderation) reviewType = ReviewTypeEnum.FinalReview;

            if (review.ReviewStatusId >= ReviewStatusEnum.Pendingmoderation) reviewType = ReviewTypeEnum.Moderation;

            await SendReviewRejectionEmailAsync(review, reviewType, approval.Comment);
        }
        private async Task SendReviewRejectionEmailAsync(BE.Review review, DTO.ReviewTypeEnum reviewType, string comment)
        {
            EmailDetails emailDetails = GetEmailDetails(review);
            var body = "midterm amendments";
            var subject = "Midterm Amendments";
            if (reviewType == ReviewTypeEnum.FinalReview)
            {
                subject = "Final Review";
                body = "final review";
            }

            if (reviewType == ReviewTypeEnum.Moderation)
            {
                subject = "Moderation";
                body = "moderation";
            }
            var mailDto = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Manager.Email },
                    From = emailDetails.Employee.Email,
                    Subject = String.Format(NotificationMessage.ReviewRejectionSubject
              , subject)
              ,
                    Body = String.Format(NotificationMessage.ReviewRejectionBody
              , Helper.ToPascalCase(emailDetails.Manager.FirstName)
              , Helper.ToPascalCase(emailDetails.Manager.Surname)
              , body
              , emailDetails.Period.Period
              , comment
              , Helper.ToPascalCase(emailDetails.Employee.FirstName)
              , Helper.ToPascalCase(emailDetails.Employee.Surname)
              , body)

                }
            };

            await _mailerService.SendAsync(mailDto);
        }

        public DTO.PlanCompleteResult IsMidTermReviewComplete(int reviewId)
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
                bool hasInvalidKpiWeighting = false;
                foreach (var kpa in kpas)
                {
                    if (!kpa.ReviewIndicators.Any())
                    {
                        result.Complete = false;
                        result.Issues.Add("Each KPA should have at least one KPI.");
                        break;
                    }
                    totalWeigting += kpa.Weighting ?? 0;
                    hasInvalidKpiWeighting = kpa.ReviewIndicators.Sum(i => i.Weighting) != 100;
                    if (hasInvalidKpiWeighting)
                    {
                        result.Complete = false;
                        result.Issues.Add("The total KPI weighting per KPA should be 100.");
                        break;
                    }
                }

                if (totalWeigting != 100)
                {
                    result.Complete = false;
                    result.Issues.Add("Total KPA weighting should equal 100.");
                }
            }

            BE.Review review = _reviewRepository.GetReview(reviewId, true);
            if (review == null) throw new BusinessRuleViolation("Invalid review.");

            DTO.Employee employee = _employeeService.GetEmployee(review.ServiceNumber);
            if (employee == null) throw new BusinessRuleViolation("Employee for this review no longer exists.");
            if (employee.RequiresCoachingReport)
            {
                IEnumerable<BE.ReviewFile> files = _fileRepository.Queryable().Where(f => f.ReviewId == reviewId && f.ReviewFileTypeId == ReviewFileTypeEnum.Coachingreport);
                if (!files.Any())
                {
                    result.Complete = false;
                    result.Issues.Add("Coaching report is required.");
                }
            }
            if (!result.Complete)
            {
                result.Issues.Insert(0, "This review may have been updated after it was sent for signature as a result the following issue(s) need to be addressed before actioning review.");
            }

            return result;
        }

        public DTO.PlanCompleteResult IsFinalReviewComplete(int reviewId)
        {

            var result = new DTO.PlanCompleteResult { Complete = true, Issues = new List<string>() };

            BE.Review review = _reviewRepository.Find(reviewId);
            if (review == null)
            {
                result.Complete = false;
                result.Issues.Add("Review not found.");
            }

            if (review != null && String.IsNullOrWhiteSpace(review.ModeratorServiceNumber))
            {
                result.Complete = false;
                result.Issues.Add("Moderator not assigned.");
            }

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

            IEnumerable<BE.ReviewFile> files = _fileRepository.Queryable().Where(f => f.ReviewId == reviewId && f.ReviewFileTypeId == ReviewFileTypeEnum.Evidence);
            if (!files.Any())
            {
                result.Complete = false;
                result.Issues.Add("Evidence report is required.");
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
                bool hasInvalidKpiWeighting = false;
                foreach (var kpa in kpas)
                {
                    if (!kpa.ReviewIndicators.Any())
                    {
                        result.Complete = false;
                        result.Issues.Add("Each KPA should have at least one KPI.");
                        break;
                    }

                    if (kpa.ReviewIndicators.Any(i => i.FinalScore == null))
                    {
                        result.Complete = false;
                        result.Issues.Add("Final score is mandatory.");
                        break;
                    }
                    totalWeigting += kpa.Weighting ?? 0;
                    hasInvalidKpiWeighting = kpa.ReviewIndicators.Sum(i => i.Weighting) != 100;
                    if (hasInvalidKpiWeighting)
                    {
                        result.Complete = false;
                        result.Issues.Add("The total KPI weighting per KPA should be 100.");
                        break;
                    }
                }

                if (totalWeigting != 100)
                {
                    result.Complete = false;
                    result.Issues.Add("Total KPA weighting should equal 100.");
                }
            }

            if (!result.Complete)
            {
                result.Issues.Insert(0, "This review may have been updated after it was sent for signature as a result the following issue(s) need to be addressed before actioning review.");
            }

            return result;
        }

        public DTO.PlanCompleteResult IsModerationComplete(int reviewId)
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

            IEnumerable<BE.ReviewFile> files = _fileRepository.Queryable().Where(f => f.ReviewId == reviewId && f.ReviewFileTypeId == ReviewFileTypeEnum.Evidence);
            if (!files.Any())
            {
                result.Complete = false;
                result.Issues.Add("Evidence report is required.");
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
                bool hasInvalidKpiWeighting = false;
                foreach (var kpa in kpas)
                {
                    if (!kpa.ReviewIndicators.Any())
                    {
                        result.Complete = false;
                        result.Issues.Add("Each KPA should have at least one KPI.");
                        break;
                    }

                    if (kpa.ReviewIndicators.Any(i => i.FinalScore == null))
                    {
                        result.Complete = false;
                        result.Issues.Add("Final score is mandatory.");
                        break;
                    }
                    totalWeigting += kpa.Weighting ?? 0;
                    hasInvalidKpiWeighting = kpa.ReviewIndicators.Sum(i => i.Weighting) != 100;
                    if (hasInvalidKpiWeighting)
                    {
                        result.Complete = false;
                        result.Issues.Add("The total KPI weighting per KPA should be 100.");
                        break;
                    }
                }

                if (totalWeigting != 100)
                {
                    result.Complete = false;
                    result.Issues.Add("Total KPA weighting should equal 100.");
                }
            }

            return result;
        }

        public DTO.Review GetReview(string serviceNumber, int periodId)
        {
            BE.Review review = _reviewRepository.GetReview(serviceNumber, periodId, false);

            DTO.Review reviewDto = null;

            if (review != null)
            {
                reviewDto = new DTO.Review
                {
                    ReviewId = review.ReviewId,
                    PeriodId = review.ReviewPeriodId,
                    ReviewStatusId = (int)review.ReviewStatusId,
                    AddedByServiceNumber = review.AddedByServiceNumber,
                    DateCreated = review.DateCreated,
                    IsLocked = review.IsLocked,
                    ServiceNumber = review.ServiceNumber,
                    ManagerServiceNumber = review.ManagerServiceNumber,
                    ModeratorServiceNumber = review.ModeratorServiceNumber
                };
            }

            return reviewDto;
        }

        public DTO.Review GetCurrentReview(string serviceNumber)
        {
            BE.Review review = _reviewRepository.Queryable()
              .FirstOrDefault(r => r.ServiceNumber == serviceNumber && !r.IsLocked && r.ReviewPeriod.Active);

            DTO.Review reviewDto = null;

            if (review != null)
            {
                reviewDto = new DTO.Review
                {
                    ReviewId = review.ReviewId,
                    PeriodId = review.ReviewPeriodId,
                    ReviewStatusId = (int)review.ReviewStatusId,
                    AddedByServiceNumber = review.AddedByServiceNumber,
                    DateCreated = review.DateCreated,
                    IsLocked = review.IsLocked,
                    ServiceNumber = review.ServiceNumber,
                    ManagerServiceNumber = review.ManagerServiceNumber,
                    ModeratorServiceNumber = review.ModeratorServiceNumber
                };
            }

            return reviewDto;
        }

        public bool ReviewPermitted(string serviceNumber, int periodId, ReviewTypeEnum reviewType)
        {
            BE.ReviewPeriod reviewPeriod = _periodRepository.Queryable().Where(p => p.ReviewPeriodId == periodId).FirstOrDefault();
            if (reviewPeriod == null) return false;

            var today = DateTime.Today;
            bool permitted = false;

            switch (reviewType)
            {
                case ReviewTypeEnum.MidtermReview:
                    if (reviewPeriod.MidTermReviewStartDate <= today && reviewPeriod.MidTermReviewEndDate >= today) permitted = true;
                    if (!permitted)
                    {
                        IEnumerable<BE.ReviewException> exceptions = _reviewExceptionRepository
                          .Queryable()
                          .Where(e => e.ExceptionServiceNumber == serviceNumber && e.ExceptionStartDate <= today && e.ExceptionEndDate >= today && e.ReviewPeriodId == periodId && e.IsDeleted == false && e.ReviewExceptionTypeId == ReviewExceptionTypeEnum.Allowmidtermreview);

                        permitted = exceptions.Any();

                    }
                    break;
                default:
                    if (reviewPeriod.FinalReviewStartDate <= today && reviewPeriod.FinalReviewEndDate >= today) permitted = true;

                    if (!permitted)
                    {
                        IEnumerable<BE.ReviewException> exceptions = _reviewExceptionRepository
                          .Queryable()
                          .Where(e => e.ExceptionServiceNumber == serviceNumber && e.ExceptionStartDate <= today && e.ExceptionEndDate >= today && e.ReviewPeriodId == periodId && e.IsDeleted == false && e.ReviewExceptionTypeId == ReviewExceptionTypeEnum.Allowfinalreview);
                        permitted = exceptions.Any();
                    }

                    break;
            }

            return permitted;
        }

        public bool ActionExempted(string serviceNumber, int periodId, int reviewExceptionTypeId)
        {
            BE.ReviewPeriod reviewPeriod = _periodRepository.Queryable().Where(p => p.ReviewPeriodId == periodId).FirstOrDefault();
            if (reviewPeriod == null) return false;

            if (!Enum.IsDefined(typeof(ReviewExceptionTypeEnum), reviewExceptionTypeId)) return false;

            var exceptionType = (ReviewExceptionTypeEnum)reviewExceptionTypeId;

            var today = DateTime.Today;

            IEnumerable<BE.ReviewException> exceptions = _reviewExceptionRepository
                    .Queryable()
                    .Where(e => e.ExceptionServiceNumber == serviceNumber && e.ExceptionStartDate <= today && e.ExceptionEndDate >= today && e.ReviewPeriodId == periodId && e.IsDeleted == false && e.ReviewExceptionTypeId == exceptionType);

            return exceptions.Any();
        }

        public IEnumerable<DTO.ReviewException> GetReviewExceptions(string managerServiceNumber, int periodId)
        {
            var today = DateTime.Today;
            return _reviewExceptionRepository
                    .Queryable()
                    .Where(e => e.ExceptionServiceNumber == managerServiceNumber && e.ExceptionStartDate <= today && e.ExceptionEndDate >= today && e.ReviewPeriodId == periodId && e.IsDeleted == false)
                    .Select(e => new DTO.ReviewException
                    {
                        ReviewExceptionId = e.ReviewExceptionId,
                        ReviewPeriodId = e.ReviewPeriodId,
                        ReviewExceptionTypeId = (int)e.ReviewExceptionTypeId,
                        ExceptionServiceNumber = e.ExceptionServiceNumber,
                        ExceptionStartDate = e.ExceptionStartDate,
                        ExceptionEndDate = e.ExceptionEndDate,
                        DateAdded = e.DateAdded,
                        AddedByServiceNumber = e.AddedByServiceNumber
                    })
                    .ToList();
        }
        public IEnumerable<DTO.ReviewDelegation> GetMyDelegators(string serviceNumber, int reviewDelegationTypeId)
        {
            if (!Enum.IsDefined(typeof(BE.ReviewDelegationTypeEnum), reviewDelegationTypeId)) throw new BusinessRuleViolation("Invalid delegation.");

            return _delegationRepository.GetMyDelegators(serviceNumber, (ReviewDelegationTypeEnum)reviewDelegationTypeId).Select(d => new DTO.ReviewDelegation
            {
                ManagerServiceNumber = d.ManagerServiceNumber,
                DelegateeServiceNumber = d.DelegateeServiceNumber,
                AddedByServiceNumber = d.AddedByServiceNumber
            });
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

        public IEnumerable<DTO.Review> GetReviewsForModeration(string moderatorServiceNumber, int periodId)
        {
            List<string> subordinatesServiceNumbers = _employeeRepository.GetDirectReports(moderatorServiceNumber).Select(e => e.ServiceNumber).ToList();

            return _reviewRepository
              .Queryable()
              .Where(r => subordinatesServiceNumbers.Contains(r.ManagerServiceNumber) && r.ReviewPeriodId == periodId && r.IsLocked == false && r.ReviewStatusId == ReviewStatusEnum.Pendingmoderation)
              .Select(review => new DTO.Review
              {
                  PeriodId = review.ReviewPeriodId,
                  ServiceNumber = review.ServiceNumber,
                  ManagerServiceNumber = review.ManagerServiceNumber,
                  ReviewId = review.ReviewId,
                  ReviewStatusId = (int)review.ReviewStatusId,
                  AddedByServiceNumber = review.AddedByServiceNumber,
                  DateCreated = review.DateCreated,
                  IsLocked = review.IsLocked
              });

        }

        public async Task RequestEvidenceAsync(EvidenceRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (String.IsNullOrWhiteSpace(request.Request)) throw new BusinessRuleViolation("Request information is required.");
            if (String.IsNullOrWhiteSpace(request.Requestor)) throw new BusinessRuleViolation("Requestor is required.");
            BE.Review review = _reviewRepository.GetReview(request.ReviewId, false);
            if (review == null) throw new BusinessRuleViolation("Review does not exist or may have been deleted.");

            EmailDetails emailDetails = GetEmailDetails(review);
            DrlEmployee moderator = _employeeRepository.Queryable().FirstOrDefault(e => e.ServiceNumber == request.Requestor);

            var mail = new MailDto
            {
                Email = new Email
                {
                    To = new string[] { emailDetails.Manager.Email },
                    From = moderator.Email,
                    Subject = NotificationMessage.EvidenceRequestSubject,
                    Body = String.Format(NotificationMessage.EvidenceRequestBody
                , Helper.ToPascalCase(emailDetails.Manager.FirstName)
               , Helper.ToPascalCase(emailDetails.Manager.Surname)
               , Helper.ToPascalCase(emailDetails.Employee.FirstName)
               , Helper.ToPascalCase(emailDetails.Employee.Surname)
               , emailDetails.Period.Period
               , request.Request
               , Helper.ToPascalCase(moderator.FirstName)
               , Helper.ToPascalCase(moderator.Surname)
               )
                }
            };

            await _mailerService.SendAsync(mail);
        }

        public IEnumerable<DTO.ReviewPeriod> GetEmployeeReviewPeriods(string serviceNumber)
        {
            return _reviewRepository
              .Include(r => r.ReviewPeriod)
              .Where(r => r.IsLocked == false && r.ServiceNumber == serviceNumber)
              .OrderBy(p => p.ReviewPeriod.ReviewPeriodId)
              .Select(reviewPeriod => new DTO.ReviewPeriod
              {
                  PeriodId = reviewPeriod.ReviewPeriod.ReviewPeriodId,
                  Period = reviewPeriod.ReviewPeriod.Period,
                  MidTermReviewStartDate = reviewPeriod.ReviewPeriod.MidTermReviewStartDate,
                  MidTermReviewEndDate = reviewPeriod.ReviewPeriod.MidTermReviewEndDate,
                  FinalReviewStartDate = reviewPeriod.ReviewPeriod.FinalReviewStartDate,
                  FinalReviewEndDate = reviewPeriod.ReviewPeriod.FinalReviewEndDate,
                  Active = reviewPeriod.ReviewPeriod.Active
              }).Distinct().ToList();
        }

        public DTO.PagedEmployeeReview GetEmployeesWithPlans(DirectReportPlansRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (String.IsNullOrWhiteSpace(request.ServiceNumber)) throw new BusinessRuleViolation("The service number of the manager requesting employee reviews is required.");
            List<string> reviewers = new List<string> { request.ServiceNumber };
            List<string> delegatorsServiceNumbers = _delegationRepository.GetMyDelegators(request.ServiceNumber).Select(d => d.AddedByServiceNumber).ToList();
            reviewers.AddRange(delegatorsServiceNumbers);
            IQueryable<BE.Review> query = _reviewRepository
                  .Queryable()
                  .OrderByDescending(e => e.ReviewId)
                  .Where(r => r.IsLocked == false && r.ReviewPeriodId == request.PeriodId && reviewers.Contains(r.ManagerServiceNumber));
            var view = new PagedEmployeeReview
            {
                TotalResults = query.Count()
            };
            List<BE.Review> reviews = query.Skip(request.Start).Take(request.NumberOfRecords).ToList();
            List<string> serviceNumbersWithReview = reviews.Select(r => r.ServiceNumber).ToList();
            List<Employee> employeesWithPlans = _employeeRepository.Queryable().Where(e => serviceNumbersWithReview.Contains(e.ServiceNumber)).OrderBy(e => e.FirstName).AsEnumerable().Select(drlEmployee => new Employee
            {
                ServiceNumber = drlEmployee.ServiceNumber,
                FirstName = Helper.ToPascalCase(drlEmployee.FirstName),
                Surname = Helper.ToPascalCase(drlEmployee.Surname),
                Designation = drlEmployee.Designation,
                Department = drlEmployee.Department,
                TaskGrade = drlEmployee.TaskGrade,
                ManagerServiceNumber = drlEmployee.ManagerServiceNumber,
                Email = drlEmployee.Email,
                DateEngaged = drlEmployee.DateEngaged,
                IsManager = drlEmployee.IsManager ?? false,
                IsActive = string.Compare(drlEmployee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false
            }).ToList();
            var employeeReviews = from r in reviews
                                  from e in employeesWithPlans
                                  where r.ServiceNumber == e.ServiceNumber
                                  select new DTO.EmployeeReview
                                  {
                                      ReviewId = r.ReviewId,
                                      PeriodId = r.ReviewPeriodId,
                                      ServiceNumber = r.ServiceNumber,
                                      FullName = $"{e.FirstName} {e.Surname}",
                                      ManagerServiceNumber = r.ManagerServiceNumber,
                                      ReviewStatusId = (int)r.ReviewStatusId,
                                      ReviewStatus = GetReviewStatusDescription(r.ReviewStatusId),
                                      AddedByServiceNumber = r.AddedByServiceNumber,
                                      DateCreated = r.DateCreated,
                                      IsLocked = r.IsLocked,
                                      IsActive = e.IsActive
                                  };
            view.FilteredResults = employeeReviews.Count();
            view.Data = employeeReviews.ToList();
            return view;
        }

        public DTO.EmployeeReview GetMyReview(MyPlanRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (String.IsNullOrWhiteSpace(request.ServiceNumber)) throw new BusinessRuleViolation("Your service  number is required.");

            BE.Drl.DrlEmployee employee = _employeeRepository.GetByServiceNumber(request.ServiceNumber);
            if (employee == null) return null;

            BE.Review review = _reviewRepository
              .Queryable()
              .FirstOrDefault(r => r.ReviewPeriodId == request.PeriodId && r.ServiceNumber == request.ServiceNumber && r.IsLocked == false);

            if (review == null) return null;

            return new EmployeeReview
            {
                ReviewId = review.ReviewId,
                PeriodId = review.ReviewPeriodId,
                ServiceNumber = review.ServiceNumber,
                FullName = $"{employee.FirstName} {employee.Surname}",
                ManagerServiceNumber = review.ManagerServiceNumber,
                ReviewStatusId = (int)review.ReviewStatusId,
                ReviewStatus = GetReviewStatusDescription(review.ReviewStatusId),
                AddedByServiceNumber = review.AddedByServiceNumber,
                DateCreated = review.DateCreated,
                IsLocked = review.IsLocked,
                IsActive = String.Compare(employee.IsActive, "Y", StringComparison.InvariantCultureIgnoreCase) == 0 ? true : false
            };
        }

        private string GetReviewStatusDescription(BE.ReviewStatusEnum reviewStatus)
        {
            string reviewStatusDescription;
            switch (reviewStatus)
            {
                case ReviewStatusEnum.Creation:
                    reviewStatusDescription = "Plan Created";
                    break;
                case ReviewStatusEnum.Pendingapproval:
                    reviewStatusDescription = "Awaiting Employee Approval";
                    break;
                case ReviewStatusEnum.Pendingmidtermreview:
                    reviewStatusDescription = "Pending Midterm Review";
                    break;
                case ReviewStatusEnum.Pendingmidtermsignature:
                    reviewStatusDescription = "Pending Midterm Sign Off";
                    break;
                case ReviewStatusEnum.Pendingfinalreview:
                    reviewStatusDescription = "Pending Final Review";
                    break;
                case ReviewStatusEnum.Pendingfinalsignature:
                    reviewStatusDescription = "Pending Final Sign Off";
                    break;
                case ReviewStatusEnum.Pendingmoderation:
                    reviewStatusDescription = "Pending Moderation";
                    break;
                case ReviewStatusEnum.Pendingmanagermoderationsignature:
                    reviewStatusDescription = "Pending Manager Moderation Sign Off";
                    break;
                case ReviewStatusEnum.Pendingmoderationsignature:
                    reviewStatusDescription = "Pending Moderation Sign Off";
                    break;
                case ReviewStatusEnum.Complete:
                    reviewStatusDescription = "Complete";
                    break;
                default:
                    reviewStatusDescription = "Invalid Plan";
                    break;
            }

            return reviewStatusDescription;
        }
    }
}
