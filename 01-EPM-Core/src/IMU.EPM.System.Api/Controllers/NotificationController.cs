
using IMU.EPM.System.Api.Filters;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Service.Contracts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;
using System.Web.Http;

namespace IMU.EPM.System.Api.Controllers
{

  [RoutePrefix("api/notifications")]
  //[EpmAuthorization]
  public class NotificationController : ApiController
  {
    public readonly INotificationService _notificationService;
    public NotificationController(INotificationService notificationService)
    {
      _notificationService = notificationService;
    }

    [Route("{newCommerNotificationId:int}/newcommernotification")]
    [HttpGet]
    public IHttpActionResult GetNewCommerNotification(int newCommerNotificationId)
    {
      NewCommerNotificationDTO notification = _notificationService.GetNewCommerNotification(newCommerNotificationId);

      if (notification == null) return NotFound();

      return Ok(notification);
    }

    [Route("newcommernotifications/{newCommerNotificationId:int}")]
    [HttpDelete]
    public IHttpActionResult DeleteNewCommerNotification(int newCommerNotificationId)
    {
      _notificationService.DeleteNewCommerNotification(newCommerNotificationId);
      return Ok();
    }

    [Route("newcommernotifications/{managerServiceNumber}")]
    [HttpGet]
    public IHttpActionResult GetNewCommerNotifications(string managerServiceNumber, int start = 0, int numberOfRecords = 10)
    {
      NewCommerNotificationView notifications = _notificationService.GetNewCommerNotifications(managerServiceNumber, start, numberOfRecords);
      return Ok(notifications);
    }


    [Route("newcommernotifications")]
    [HttpPost]
    public async Task<IHttpActionResult> GetNewCommerNotifications(NewCommerNotificationDTO request)
    {
      if (request == null) return BadRequest();
      await _notificationService.RelayNewCommerNotificationAsync(request);
      return Ok();
    }

    [Route("schedules")]
    [HttpPost]
    public async Task<IHttpActionResult> ScheduleMeeting(ScheduleDTO request)
    {
      if (request == null) return BadRequest();

      await _notificationService.ScheduleMeetingAsync(request);

      return Ok();
    }

    [Route("schedules/{serviceNumber}")]
    [HttpGet]
    public IHttpActionResult GetMySchedule(string serviceNumber)
    {
      IEnumerable<ScheduleDTO> meetings = _notificationService.GetMySchedule(serviceNumber);

      return Ok(meetings);
    }


    [Route("schedules/{scheduleId:int}/download")]
    [HttpGet]
    public async Task<HttpResponseMessage> DownloadMeetingCard(int scheduleId)
    {
      HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.BadRequest);
      byte[] cardBytes = null;
      try
      {
        cardBytes = _notificationService.GetVCard(scheduleId);
      }
      catch (Service.BusinessRuleViolation)
      {
        return response;
      }

      response = CreateFileAttachmentResponse(Request, cardBytes, "Meeting.vcs", "application/octet-stream");

      return await Task.FromResult(response);
    }

    [Route("schedules/{scheduleId:int}/delete")]
    [HttpDelete]
    public async Task<IHttpActionResult> DeleteMeeting(int scheduleId)
    {
      await _notificationService.DeleteMeetingSchedule(scheduleId);

      return Ok();
    }

    private HttpResponseMessage CreateFileAttachmentResponse(HttpRequestMessage request, byte[] fileBytes, string fileName, string contentType)
    {
      var memoryStream = new MemoryStream(fileBytes);
      var response = request.CreateResponse(HttpStatusCode.OK);
      response.Content = new StreamContent(memoryStream);
      response.Content.Headers.ContentDisposition = new global::System.Net.Http.Headers.ContentDispositionHeaderValue(DispositionTypeNames.Attachment);
      response.Content.Headers.ContentDisposition.FileName = fileName;
      response.Content.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
      return response;
    }
  }
}
