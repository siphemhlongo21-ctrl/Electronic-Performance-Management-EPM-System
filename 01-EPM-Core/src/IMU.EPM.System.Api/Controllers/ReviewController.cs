using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;
using System.Web.Http;
using IMU.EPM.System.Api.Filters;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Service.Contracts;
namespace IMU.EPM.System.Api.Controllers
{
  [RoutePrefix("api/review")]
  [Authorize]
  public class ReviewController : ApiController
  {

    private readonly IPlanService _planService;
    private readonly IReviewService _reviewService;
    private readonly IReportService _reportService;
    public ReviewController(IPlanService planService
      , IReviewService reviewservice
      , IReportService reportService)
    {
      _planService = planService;
      _reviewService = reviewservice;
      _reportService = reportService;
    }

    [Route("performanceareas")]
    [HttpPost]
    public async Task<IHttpActionResult> UpdateKpas(IEnumerable<ReviewKeyPerformanceArea> kpas)
    {
      await _reviewService.UpdateKpasAsync(kpas, User.Identity.Name);
      return Ok();
    }

    [Route("indicators")]
    [HttpPost]
    public async Task<IHttpActionResult> UpdateScores(IEnumerable<ReviewIndicator> kpis)
    {
      await _reviewService.UpdateKpisAsync(kpis);
      return Ok();
    }

    [Route("performanceareas/final")]
    [HttpPost]
    public async Task<IHttpActionResult> FinalScore(IEnumerable<ReviewKeyPerformanceArea> kpas)
    {
      await _reviewService.UpdateFinalKpasAsync(kpas);
      return Ok();
    }

    [Route("{reviewId:int}/type/{reviewType:int}/approveable")]
    [HttpGet]
    public async Task<IHttpActionResult> ReviewCanBeApproved(int reviewId, int reviewType)
    {
      PlanCompleteResult result;
      if (reviewType == 0)
      {
        result = await Task.Run(() => _planService.IsPlanCreationApprovable(reviewId));
        return Ok(result);
      }
      var reviewTypeEnum = (ReviewTypeEnum)reviewType;
      switch (reviewTypeEnum)
      {
        case ReviewTypeEnum.MidtermReview:
          result = await Task.Run(() => _reviewService.IsMidTermReviewComplete(reviewId));
          break;
        case ReviewTypeEnum.FinalReview:
          result = await Task.Run(() => _reviewService.IsFinalReviewComplete(reviewId));
          break;
        default:
          result = await Task.Run(() => _reviewService.IsModerationComplete(reviewId));
          break;
      }
      return Ok(result);
    }

    [Route("{serviceNumber}/{period:int}")]
    [HttpGet()]
    public async Task<IHttpActionResult> Get(string serviceNumber, int period)
    {
      Review review = await Task.Run(() => _reviewService.GetReview(serviceNumber, period));
      if (review == null) return NotFound();
      return Ok(review);
    }

    [Route("{serviceNumber}")]
    [HttpGet()]
    public async Task<IHttpActionResult> GetCurrentReview(string serviceNumber)
    {
      Review review = await Task.Run(() => _reviewService.GetCurrentReview(serviceNumber));
      if (review == null) return NotFound();
      return Ok(review);
    }

    [Route("moderation/approval/manager")]
    [HttpPost]
    public async Task<IHttpActionResult> EmployeeApproval(ModerationApproval approval)
    {
      if (approval == null) return BadRequest();
      approval.ApproverServiceNumber = User.Identity.Name;
      await _reviewService.ManagerModerationSignOffAsync(approval);
      return Ok();
    }


    [Route("{reviewId:int}/{reviewTypeId:int}/signature/employee/")]
    [HttpPost]
    public async Task<IHttpActionResult> SendPlanForEmployeeSignature(int reviewId, int reviewTypeId)
    {
      if (!Enum.IsDefined(typeof(ReviewTypeEnum), reviewTypeId)) return BadRequest();
      await _reviewService.SendPlanForEmployeeSignatureAsync(reviewId, (ReviewTypeEnum)reviewTypeId);
      return Ok();
    }

    [Route("sign/employee")]
    [HttpPost]
    public async Task<IHttpActionResult> SignOff(Approval approval)
    {
      if (approval == null) return BadRequest();
      approval.ServiceNumber = User.Identity.Name;
      await _reviewService.SignOffReviewAsync(approval);
      return Ok();
    }

    [Route("reject/employee")]
    [HttpPost]
    public async Task<IHttpActionResult> Reject(ReviewApproval approval)
    {
      if (approval == null) return BadRequest();
      approval.ApproverServiceNumber = User.Identity.Name;
      await _reviewService.RejectReviewAsync(approval);
      return Ok();
    }

    [Route("{reviewId:int}/printscoresheet")]
    [HttpGet]
    public async Task<HttpResponseMessage> PrintScoreSummary(int reviewId)
    {
      HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.BadRequest);
      byte[] fileBytes = _reportService.FinalScoreSumaryReport(reviewId);
      var memoryStream = new MemoryStream(fileBytes);
      var contentLength = fileBytes.Length;
      response = Request.CreateResponse(HttpStatusCode.OK);
      response.Content = new StreamContent(memoryStream);
      response.Content.Headers.ContentDisposition = new global::System.Net.Http.Headers.ContentDispositionHeaderValue(DispositionTypeNames.Inline);
      response.Content.Headers.ContentDisposition.FileName = $"{Guid.NewGuid()}.pdf";
      response.Content.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
      return await Task.FromResult(response);
    }

    [Route("{reviewId:int}/fullreport")]
    [HttpGet]
    [AllowAnonymous]
    public async Task<HttpResponseMessage> PrintFullReport(int reviewId)
    {
      HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.BadRequest);
      byte[] fileBytes = _reportService.FullReport(reviewId);
      var memoryStream = new MemoryStream(fileBytes);
      var contentLength = fileBytes.Length;
      response = Request.CreateResponse(HttpStatusCode.OK);
      response.Content = new StreamContent(memoryStream);
      response.Content.Headers.ContentDisposition = new global::System.Net.Http.Headers.ContentDispositionHeaderValue(DispositionTypeNames.Inline);
      response.Content.Headers.ContentDisposition.FileName = $"{Guid.NewGuid()}.pdf";
      response.Content.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
      return await Task.FromResult(response);
    }


    [Route("delegators/{serviceNumber}/{reviewDelegationTypeId:int}")]
    [HttpGet]
    public async Task<IHttpActionResult> Delegators(string serviceNumber, int reviewDelegationTypeId)
    {
      if (String.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
      IEnumerable<ReviewDelegation> delegators = await Task.Run(() => _reviewService.GetMyDelegators(serviceNumber, reviewDelegationTypeId));
      return Ok(delegators);
    }

    [Route("permitted/{serviceNumber}/{periodId:int}/{reviewType:int}")]
    [HttpGet]
    public async Task<IHttpActionResult> Permitted(string serviceNumber, int periodId, int reviewType)
    {
      if (String.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
      if (!Enum.IsDefined(typeof(ReviewTypeEnum), reviewType)) return BadRequest();
      bool permitted = await Task.Run(() => _reviewService.ReviewPermitted(serviceNumber, periodId, (ReviewTypeEnum)reviewType));
      return Ok(permitted);
    }

    [Route("actionpermitted/{serviceNumber}/{periodId:int}/{reviewExceptionTypeId:int}")]
    [HttpGet]
    public async Task<IHttpActionResult> ActionPermitted(string serviceNumber, int periodId, int reviewExceptionTypeId)
    {
      if (String.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
      bool allowed = await Task.Run(() => _reviewService.ActionExempted(serviceNumber, periodId, reviewExceptionTypeId));
      return Ok(allowed);
    }

    [Route("exceptions/{managerServiceNumber}/{periodId:int}")]
    [HttpGet]
    public async Task<IHttpActionResult> GetReviewExceptions(string managerServiceNumber, int periodId)
    {
      if (String.IsNullOrWhiteSpace(managerServiceNumber)) return BadRequest();
      IEnumerable<ReviewException> exceptions = await Task.Run(() => _reviewService.GetReviewExceptions(managerServiceNumber, periodId));
      return Ok(exceptions);
    }

    [Route("moderation/{moderatorServiceNumber}/{periodId:int}")]
    [HttpGet]
    public async Task<IHttpActionResult> GetReviewsForModeration(string moderatorServiceNumber, int periodId)
    {
      if (String.IsNullOrWhiteSpace(moderatorServiceNumber)) return BadRequest();
      IEnumerable<Review> reviewsPendingModeration = await Task.Run(() => _reviewService.GetReviewsForModeration(moderatorServiceNumber, periodId));
      return Ok(reviewsPendingModeration);
    }

    [Route("requestevidence")]
    [HttpPost]
    public async Task<IHttpActionResult> RequestEvidence(EvidenceRequest request)
    {
      if (request == null) return BadRequest("Invalid evidence request.");
      request.Requestor = User.Identity.Name;
      await _reviewService.RequestEvidenceAsync(request);
      return Ok();
    }

    [Route("periods/{serviceNumber}")]
    [HttpGet]
    public async Task<IHttpActionResult> GetReviewPeriods(string serviceNumber)
    {
      if (String.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
      IEnumerable<ReviewPeriod> reviewsPeriods = await Task.Run(() => _reviewService.GetEmployeeReviewPeriods(serviceNumber));
      return Ok(reviewsPeriods);
    }

    [Route("employeereviews")]
    [HttpPost]
    public async Task<IHttpActionResult> GetEmployeesReviews(DirectReportPlansRequest request)
    {
      if (request == null) return BadRequest();
      PagedEmployeeReview reviews = await Task.Run(() => _reviewService.GetEmployeesWithPlans(request));
      return Ok(reviews);
    }

    [Route("employeereview")]
    [HttpPost]
    public async Task<IHttpActionResult> GetMyReview(MyPlanRequest request)
    {
      if (request == null) return BadRequest();
      EmployeeReview employeeReview = await Task.Run(() => _reviewService.GetMyReview(request));
      if (employeeReview == null) return NotFound();
      return Ok(employeeReview);
    }
  }
}
