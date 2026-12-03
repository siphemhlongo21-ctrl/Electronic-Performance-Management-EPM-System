using IMU.EPM.System.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
    public interface IPlanService
    {
        Task SavePlanAsync(DTO.Review review);
        IEnumerable<DTO.ReviewPeriod> GetReviewPeriods();
        DTO.ReviewPeriod GetActivePeriod();
        IEnumerable<DTO.ReviewPeriod> GetActivePeriods();
        DTO.ReviewPeriod GetPeriod(int periodId);
        Task SaveObjectiveAsync(DTO.ReviewObjective objective);
        DTO.Review GetPlan(string serviceNumber, int periodId);
        DTO.Review GetPlan(string serviceNumber, int periodId, DTO.ReviewStageEnum reviewStage);
        DTO.Review GetPlan(int reviewId);
        DTO.ReviewObjective GetReviewObjective(int reviewId);
        Task SaveCompetencyAsync(DTO.Competency competency);
        IEnumerable<DTO.Competency> GetCompetencies(int reviewId);
        Task DeleteCompetencyAsync(int competencyId);
        IEnumerable<DTO.ReviewLearningPlan> GetLearningPlans(int reviewId);
        Task SaveLearningPlanAsync(DTO.ReviewLearningPlan learningPlan);
        Task DeleteLearningPlanAsync(int learningPlanId);
        Task SaveKpaAsync(DTO.ReviewKeyPerformanceArea kpa);
        IEnumerable<DTO.ReviewKeyPerformanceArea> GetKpas(int reviewId);
        Task DeleteKpaAsync(int keyPerformanceAreaId);
        Task SaveKpiAsync(DTO.ReviewIndicator indicator);
        IEnumerable<DTO.ReviewIndicator> GetIndicators(int reviewPerformanceAreaId);
        Task DeleteKpiAsync(int performanceIndicatorId, string userServiceNumber);
        Task RejectPlanAsync(DTO.ReviewApproval approval);
        Task ApprovePlanAsync(int reviewId, string approverServiceNumber);
        Task SendPlanForEmployeeApprovalAsync(int reviewId);
        bool IsPlanCreationComplete(int reviewId);
        DTO.EmployeeWithPlanResult DoEmployeesHaveAPlanCreatedForPeriod(int periodId, List<string> serviceNumbers);
        Task TransferPlanAsync(DTO.TransferPlanRequest request);
        Task CopyPlanAsync(CopyPlanRequest request, string addedByServiceNumber);
        Task TransferPlanToManagerAsync(DTO.TransferPlanToManager transferPlanToManager);
        Task ApprovePlanOnBehalfOfEmployeeAsync(DTO.PlanApprovalFile file, string approverServiceNumber);
        bool CanPlanBeTransferred(int reviewId);
        bool ActionApproved(int reviewId, DTO.ReviewStageEnum reviewStage, ReviewActionEnum reviewAction);
        DTO.PlanCompleteResult IsPlanCreationApprovable(int reviewId);
    }
}
