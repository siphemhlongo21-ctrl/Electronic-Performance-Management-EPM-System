using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using IMU.EPM.System.Api.Filters;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Service.Contracts;

namespace IMU.EPM.System.Api.Controllers
{
    [RoutePrefix("api/plan")]
    //[EpmAuthorization]
    public class PlanController : ApiController
    {
        private readonly IPlanService _planService;
        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        [Route("create")]
        [HttpPost]
        public async Task<IHttpActionResult> Create(Review review)
        {
            if (review == null) return BadRequest("Invalid review");
            review.AddedByServiceNumber = User.Identity.Name;
            await _planService.SavePlanAsync(review);
            return Ok(review);
        }

        [Route("{serviceNumber}/{period:int}")]
        [HttpGet()]
        public async Task<IHttpActionResult> Get(string serviceNumber, int period)
        {
            Review review = await Task.Run(() => _planService.GetPlan(serviceNumber, period));
            if (review == null) return NotFound();
            return Ok(review);
        }

        [Route("{serviceNumber}/{period:int}/{reviewStageId:int}")]
        [HttpGet()]
        public async Task<IHttpActionResult> GetPlanInState(string serviceNumber, int period, int reviewStageId)
        {
            if (!Enum.IsDefined(typeof(ReviewStageEnum), reviewStageId)) return BadRequest();
            Review review = await Task.Run(() => _planService.GetPlan(serviceNumber, period, (ReviewStageEnum)reviewStageId));
            if (review == null) return NotFound();
            return Ok(review);
        }


        [Route("{reviewId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetPlan(int reviewId)
        {
            Review review = await Task.Run(() => _planService.GetPlan(reviewId));
            if (review == null) return NotFound();
            return Ok(review);
        }

        [Route("reject")]
        [HttpPost()]
        public async Task<IHttpActionResult> Reject(ReviewApproval approval)
        {
            if (approval == null) return BadRequest();
            await _planService.RejectPlanAsync(approval);
            return Ok(approval);
        }

        [Route("approve")]
        [HttpPost]
        public async Task<IHttpActionResult> Approve(ReviewApproval approval)
        {
            if (approval == null) return BadRequest();
            approval.ApproverServiceNumber = User.Identity.Name;
            await _planService.ApprovePlanAsync(approval.ReviewId, approval.ApproverServiceNumber);
            return Ok();
        }

        [Route("approval/employee")]
        [HttpPost]
        public async Task<IHttpActionResult> EmployeeApproval([FromBody] int reviewId)
        {
            await _planService.SendPlanForEmployeeApprovalAsync(reviewId);
            return Ok();
        }

        [Route("objectives")]
        [HttpPost()]
        public async Task<IHttpActionResult> Objectives(ReviewObjective objective)
        {
            if (objective == null) return BadRequest("Invalid objectives.");
            objective.AddedByServiceNumber = User.Identity.Name;
            await _planService.SaveObjectiveAsync(objective);
            return Ok(objective);
        }

        [Route("{reviewId:int}/objectives")]
        [HttpGet()]
        public async Task<IHttpActionResult> GetObjectives(int reviewId)
        {
            ReviewObjective objective = await Task.Run(() => _planService.GetReviewObjective(reviewId));
            if (objective == null) return NotFound();
            return Ok(objective);
        }

        [Route("competencies")]
        [HttpPost()]
        public async Task<IHttpActionResult> Competency(Competency competency)
        {
            if (competency == null) return BadRequest("Invalid competency.");
            competency.AddedByServiceNumber = User.Identity.Name;
            await _planService.SaveCompetencyAsync(competency);
            return Ok(competency);
        }

        [Route("{reviewId:int}/competencies")]
        [HttpGet()]
        public async Task<IHttpActionResult> GetCompetencies(int reviewId)
        {
            IEnumerable<Competency> competencies = await Task.Run(() => _planService.GetCompetencies(reviewId));
            return Ok(competencies);
        }

        [Route("competencies/{competencyId:int}")]
        [HttpDelete()]
        public async Task<IHttpActionResult> DeleteCompetencies(int competencyId)
        {
            await _planService.DeleteCompetencyAsync(competencyId);
            return Ok();
        }
        [Route("{reviewId:int}/learningplans")]
        [HttpGet()]
        public async Task<IHttpActionResult> LearningPlans(int reviewId)
        {
            IEnumerable<ReviewLearningPlan> learningplans = await Task.Run(() => _planService.GetLearningPlans(reviewId));
            return Ok(learningplans);
        }

        [Route("learningplans")]
        [HttpPost()]
        public async Task<IHttpActionResult> LearningPlan(ReviewLearningPlan learningPlan)
        {
            if (learningPlan == null) return BadRequest("Invalid learning plan.");
            learningPlan.AddedByServiceNumber = User.Identity.Name;
            await _planService.SaveLearningPlanAsync(learningPlan);
            return Ok(learningPlan);
        }

        [Route("learningplans/{learningPlanId:int}")]
        [HttpDelete()]
        public async Task<IHttpActionResult> DeleteLearningPlan(int learningPlanId)
        {
            await _planService.DeleteLearningPlanAsync(learningPlanId);
            return Ok();
        }

        [HttpGet]
        [Route("periods")]
        public async Task<IHttpActionResult> Periods()
        {
            IEnumerable<ReviewPeriod> periods = await Task.Run(() => _planService.GetReviewPeriods());
            return Ok(periods);
        }
        [Route("kpas")]
        [HttpPost]
        public async Task<IHttpActionResult> Kpa(ReviewKeyPerformanceArea kpa)
        {
            if (kpa == null) return BadRequest("Invalid KPA.");
            kpa.AddedByServiceNumber = User.Identity.Name;
            await _planService.SaveKpaAsync(kpa);
            return Ok(kpa);
        }

        [Route("{reviewId:int}/kpas")]
        [HttpGet]
        public async Task<IHttpActionResult> Kpas(int reviewId)
        {
            IEnumerable<ReviewKeyPerformanceArea> kpas = await Task.Run(() => _planService.GetKpas(reviewId));
            return Ok(kpas);
        }

        [Route("kpas/{keyPerformanceAreaId:int}")]
        [HttpDelete]
        public async Task<IHttpActionResult> DeleteKpas(int keyPerformanceAreaId)
        {
            await _planService.DeleteKpaAsync(keyPerformanceAreaId);
            return Ok();
        }

        [Route("performanceindicators")]
        [HttpPost]
        public async Task<IHttpActionResult> Kpi(ReviewIndicator kpi)
        {
            if (kpi == null) return BadRequest();
            kpi.AddedByServiceNumber = User.Identity.Name;
            await _planService.SaveKpiAsync(kpi);
            return Ok(kpi);
        }

        [Route("performanceindicators/{reviewPerformanceAreaId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> Kpis(int reviewPerformanceAreaId)
        {
            IEnumerable<ReviewIndicator> kpis = await Task.Run(() => _planService.GetIndicators(reviewPerformanceAreaId));
            return Ok(kpis);
        }

        [Route("performanceindicators/{performanceIndicatorId:int}")]
        [HttpDelete]
        public async Task<IHttpActionResult> DeleteKpi(int performanceIndicatorId)
        {
            await _planService.DeleteKpiAsync(performanceIndicatorId, User.Identity.Name);
            return Ok();
        }

        [Route("{reviewId:int}/complete")]
        [HttpGet]
        public async Task<IHttpActionResult> Complete(int reviewId)
        {
            bool complete = await Task.Run(() => _planService.IsPlanCreationComplete(reviewId));
            return Ok(complete);
        }

        [Route("{reviewId:int}/canbetransferred")]
        [HttpGet]
        public async Task<IHttpActionResult> CanBeTransferred(int reviewId)
        {
            bool canBeTransferred = await Task.Run(() => _planService.CanPlanBeTransferred(reviewId));
            return Ok(canBeTransferred);
        }

        [Route("activeperiod")]
        [HttpGet]
        public async Task<IHttpActionResult> ActivePeriod()
        {
            ReviewPeriod period = await Task.Run(() => _planService.GetActivePeriod());
            if (period == null) return NotFound();
            return Ok(period);
        }

        [Route("activeperiods")]
        [HttpGet]
        public async Task<IHttpActionResult> ActivePeriods()
        {
            IEnumerable<ReviewPeriod> periods = await Task.Run(() => _planService.GetActivePeriods());
            return Ok(periods);
        }

        [Route("period/{periodId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> Period(int periodId)
        {
            ReviewPeriod period = await Task.Run(() => _planService.GetPeriod(periodId));
            if (period == null) return NotFound();
            return Ok(period);
        }

        [Route("employeeswithplan")]
        [HttpPost]
        public async Task<IHttpActionResult> EmployeeWithPlanForPeriod(EmployeeWithPlanRequest employeeWithPlanRequest)
        {
            if (employeeWithPlanRequest == null) return BadRequest();
            EmployeeWithPlanResult result = await Task.Run(() => _planService.DoEmployeesHaveAPlanCreatedForPeriod(employeeWithPlanRequest.PeriodId, employeeWithPlanRequest.ServiceNumbers));
            return Ok(result);
        }

        [Route("transfer")]
        [HttpPost]
        public async Task<IHttpActionResult> Transfer(TransferPlanRequest request)
        {
            if (request == null) return BadRequest();
            request.AddedByServiceNumber = User.Identity.Name;
            await _planService.TransferPlanAsync(request);
            return Ok();
        }

        [Route("copy")]
        [HttpPost]
        public async Task<IHttpActionResult> Copy(CopyPlanRequest request)
        {
            if (request == null) return BadRequest();
            await _planService.CopyPlanAsync(request, User.Identity.Name);
            return Ok();
        }

        [Route("transfer/employee")]
        [HttpPost]
        public async Task<IHttpActionResult> TransferToManager(TransferPlanToManager transferPlanToManager)
        {
            if (transferPlanToManager == null) return BadRequest();
            transferPlanToManager.TransferedBy = User.Identity.Name;
            await _planService.TransferPlanToManagerAsync(transferPlanToManager);
            return Ok();
        }

        [Route("{reviewId:int}/stage/{reviewStageId:int}/action/{actionId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> ActionApproved(int reviewId, int reviewStageId, int actionId)
        {
            if (!Enum.IsDefined(typeof(ReviewStageEnum), reviewStageId)) return BadRequest("Invalid review stage.");
            if (!Enum.IsDefined(typeof(ReviewActionEnum), actionId)) return BadRequest("Invalid review action.");
            bool approved = await Task.Run(() => _planService.ActionApproved(reviewId, (ReviewStageEnum)reviewStageId, (ReviewActionEnum)actionId));
            return Ok(approved);
        }
    }
}
