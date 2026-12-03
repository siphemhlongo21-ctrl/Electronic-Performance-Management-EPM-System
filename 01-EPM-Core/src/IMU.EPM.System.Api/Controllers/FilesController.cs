using IMU.EPM.System.Api.Filters;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Service.Contracts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace IMU.EPM.System.Api.Controllers
{
  //[EpmAuthorization]
  public class FilesController : ApiController
  {
    private readonly IFileService _fileService;
    private readonly IPlanService _planService;
    public FilesController(IFileService fileService
      , IPlanService planService)
    {
      _fileService = fileService;
      _planService = planService;
    }

    [Route("api/file/{reviewFileId:int}")]
    [HttpGet]
    public async Task<HttpResponseMessage> DownloadAsync(int reviewFileId)
    {
      HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.BadRequest);

      ReviewFile file = _fileService.GetFile(reviewFileId);

      if (file == null) return response;

      byte[] fileBytes = Convert.FromBase64String(file.FileBase64);
      var memoryStream = new MemoryStream(fileBytes);
      var contentLength = fileBytes.Length;
      response = Request.CreateResponse(HttpStatusCode.OK);
      response.Content = new StreamContent(memoryStream);
      response.Content.Headers.ContentDisposition = new global::System.Net.Http.Headers.ContentDispositionHeaderValue("attachment");
      response.Content.Headers.ContentDisposition.FileName = file.FileName;
      response.Content.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
      return await Task.FromResult(response);
    }

    [Route("api/review/{reviewId:int}/files")]
    [HttpGet]
    public IHttpActionResult Files(int reviewId, int start = 0, int numberOfRecords = 10)
    {
      PagedReviewFile files = _fileService.GetReviewFiles(reviewId, start, numberOfRecords);
      return Ok(files);
    }

    [Route("api/file/{reviewFileId:int}/delete")]
    [HttpDelete]
    public IHttpActionResult DeleteFile(int reviewFileId)
    {
      _fileService.DeleteFile(reviewFileId);
      return Ok();
    }

    [Route("api/files")]
    [HttpPost]
    public IHttpActionResult Upload(ReviewFile file)
    {
      if (file == null) return BadRequest("Invalid file upload request.");
      file.AddedBy = User.Identity.Name;
      _fileService.UploadFile(file);
      return Ok(file);
    }

    [Route("api/review/{reviewId:int}/files/type/{reviewFileTypeId:int}")]
    [HttpGet]
    public IHttpActionResult Files(int reviewId, int reviewFileTypeId)
    {
      IEnumerable<DTO.ReviewFile> files = _fileService.GetReviewFiles(reviewId, reviewFileTypeId);
      return Ok(files);
    }

    [Route("api/file/approval/{reviewId:int}/stage/{approvalStageId:int}")]
    [HttpGet]
    public IHttpActionResult ApprovalFile(int reviewId, int approvalStageId)
    {
      DTO.PlanApprovalFile file = _fileService.GetPlanApprovalFile(reviewId, approvalStageId);
      if (file == null) return NotFound();
      return Ok(file);
    }

    [Route("api/file/approval")]
    [HttpPost]
    public async Task<IHttpActionResult> UploadApproval(PlanApprovalFile file)
    {
      if (file == null) return BadRequest("Invalid file upload request.");
      if (!IsValidFileExtension(file.FileName)) return BadRequest("Invalid file.");
      file.AddedBy = User.Identity.Name;
      await _planService.ApprovePlanOnBehalfOfEmployeeAsync(file, User.Identity.Name);
      return Ok(file);
    }

    private bool IsValidFileExtension(string fileName)
    {
      if (string.IsNullOrWhiteSpace(fileName)) return false;
      string fileExtension = global::System.IO.Path.GetExtension(fileName);
      if (string.IsNullOrWhiteSpace(fileExtension)) return false;
      return Helpers.Constants.AllowedFileExtensions.Contains(fileExtension.ToLower());
    }

    [Route("api/file/approval/Replacement")]
    [HttpPost]
    public async Task<IHttpActionResult> UploadApprovalReplacement(PlanApprovalReplacementFile file)
    {
      if (file == null) return BadRequest("Invalid file replacement request.");
      if (!IsValidFileExtension(file.FileName)) return BadRequest("Invalid file.");
      file.AddedBy = User.Identity.Name;
      await _fileService.UploadPlanApprovalReplacementFileAsync(file);
      return Ok(file);
    }

    [Route("api/link")]
    [HttpPost]
    public IHttpActionResult SaveLink(ReviewFileUploadLink link)
    {
      if (link == null) return BadRequest("Missing link information.");

      _fileService.SaveLink(link);

      return Ok();
    }

    [Route("api/link/{reviewFileUploadLinkId:int}/delete")]
    [HttpDelete]
    public IHttpActionResult DeleteLink(int reviewFileUploadLinkId)
    {
      _fileService.DeleteLink(reviewFileUploadLinkId);
      return Ok();
    }

    [Route("api/review/{reviewId:int}/link")]
    [HttpGet]
    public IHttpActionResult Links(int reviewId)
    {
      IEnumerable<DTO.ReviewFileUploadLink> links = _fileService.GetFileLinks(reviewId);
      return Ok(links);
    }


    [Route("api/review/{reviewId:int}/link/type/{reviewFileTypeId:int}")]
    [HttpGet]
    public IHttpActionResult Links(int reviewId, int reviewFileTypeId)
    {
      IEnumerable<DTO.ReviewFileUploadLink> links = _fileService.GetFileLinks(reviewId).Where(l => l.ReviewFileTypeId == reviewFileTypeId);
      return Ok(links);
    }

    [Route("api/file/approval/{reviewId:int}/stage/{approvalStageId:int}/download")]
    [HttpGet]
    public async Task<HttpResponseMessage> DownloadApprovalFileAsync(int reviewId, int approvalStageId)
    {
      HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.BadRequest);

      PlanApprovalFile file = _fileService.DownloadPlanApprovalFile(reviewId, approvalStageId);

      if (file == null) return Request.CreateResponse(HttpStatusCode.NotFound);

      byte[] fileBytes = Convert.FromBase64String(file.FileBase64);
      var memoryStream = new MemoryStream(fileBytes);
      response = Request.CreateResponse(HttpStatusCode.OK);
      response.Content = new StreamContent(memoryStream);
      response.Content.Headers.ContentDisposition = new global::System.Net.Http.Headers.ContentDispositionHeaderValue("attachment");
      response.Content.Headers.ContentDisposition.FileName = file.FileName;
      response.Content.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
      return await Task.FromResult(response);
    }

  }
}
