using IMU.EPM.System.Api.Filters;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace IMU.EPM.System.Api.Controllers
{
  [RoutePrefix("api/administration")]
  [Authorize(Roles = "Admin")]
  public class AdministrationController : ApiController
  {
    private readonly IAdministrationService _administrationService;
    public AdministrationController(IAdministrationService administrationService)
    {
      _administrationService = administrationService;
    }

    [Route("financialyear")]
    [HttpPost]
    public IHttpActionResult SaveFinancialYear(DTO.ReviewPeriod period)
    {
      if (period == null) return BadRequest();
      period.AddedByServiceNumber = User.Identity.Name;
      _administrationService.SavePeriod(period);
      return Ok();
    }

    [Route("exception")]
    [HttpPost]
    public async Task<IHttpActionResult> Exception(ReviewException exceptionRequest)
    {
      if (exceptionRequest == null) return BadRequest();
      exceptionRequest.AddedByServiceNumber = User.Identity.Name;
      await _administrationService.SaveExceptionAsync(exceptionRequest);
      return Ok();
    }

    [Route("exceptions/delete")]
    [HttpPost]
    public async Task<IHttpActionResult> DeleteException(ReviewException exceptionRequest)
    {
      if (exceptionRequest == null) return BadRequest();
      exceptionRequest.AddedByServiceNumber = User.Identity.Name;
      await _administrationService.DeleteExceptionAsync(exceptionRequest);
      return Ok();
    }

    [Route("exceptions")]
    [HttpGet]
    public IHttpActionResult GetExceptions(int start = 0, int numberOfRecords = 10)
    {
      ReviewExceptionView reviewExceptions = _administrationService.GetExceptions(start, numberOfRecords);
      return Ok(reviewExceptions);
    }

    [Route("exceptiontypes")]
    [HttpGet]
    public IHttpActionResult GetExceptionTypes()
    {
      IEnumerable<ReviewExceptionType> reviewExceptionTypes = _administrationService.GetExceptionTypes();
      return Ok(reviewExceptionTypes);
    }
  }
}
