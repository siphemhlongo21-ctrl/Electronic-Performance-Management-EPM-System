using IMU.EPM.System.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
  public interface IReviewService
  {
    void UploadFile(DTO.ReviewFile file);
    Task UpdateKpasAsync(IEnumerable<DTO.ReviewKeyPerformanceArea> kpas, string userServiceNumber);
    Task UpdateFinalKpasAsync(IEnumerable<DTO.ReviewKeyPerformanceArea> kpas);
    IEnumerable<DTO.ReviewFile> GetReviewFiles(int reviewId);
    IEnumerable<DTO.ReviewFile> GetReviewFiles(int reviewId, int reviewFileTypeId);
    void DeleteFile(int reviewFileId);
    DTO.PlanCompleteResult IsMidTermReviewComplete(int reviewId);
    DTO.PlanCompleteResult IsFinalReviewComplete(int reviewId);
    DTO.PlanCompleteResult IsModerationComplete(int reviewId);
    DTO.Review GetReview(string serviceNumber, int periodId);
    DTO.Review GetCurrentReview(string serviceNumber);
    Task SendPlanForEmployeeSignatureAsync(int reviewId, DTO.ReviewTypeEnum reviewType);
    Task SignOffReviewAsync(DTO.Approval approval);
    Task RejectReviewAsync(DTO.ReviewApproval approval);
    IEnumerable<DTO.ReviewDelegation> GetMyDelegators(string serviceNumber, int reviewDelegationTypeId);
    bool ReviewPermitted(string serviceNumber, int periodId, ReviewTypeEnum reviewType);
    IEnumerable<DTO.Review> GetReviewsForModeration(string moderatorServiceNumber, int periodId);
    Task RequestEvidenceAsync(EvidenceRequest request);
    IEnumerable<DTO.ReviewPeriod> GetEmployeeReviewPeriods(string serviceNumber);
    DTO.PagedEmployeeReview GetEmployeesWithPlans(DirectReportPlansRequest request);
    DTO.EmployeeReview GetMyReview(MyPlanRequest request);
    bool ActionExempted(string serviceNumber, int periodId, int reviewExceptionTypeId);
    Task UpdateKpisAsync(IEnumerable<DTO.ReviewIndicator> kpis);
    Task ManagerModerationSignOffAsync(DTO.ModerationApproval approval);
    IEnumerable<DTO.ReviewException> GetReviewExceptions(string managerServiceNumber, int periodId);
  }
}
