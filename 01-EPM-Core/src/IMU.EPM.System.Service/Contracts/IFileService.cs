using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
  public interface IFileService
  {
    void UploadFile(DTO.ReviewFile file);
    void DeleteFile(int reviewFileId);
    IEnumerable<DTO.ReviewFile> GetReviewFiles(int reviewId, int reviewFileTypeId);
    DTO.PagedReviewFile GetReviewFiles(int reviewId, int start, int numberOfRecords);
    DTO.ReviewFile GetFile(int reviewId);
    DTO.PlanApprovalFile GetPlanApprovalFile(int reviewId, int planApprovalStageId);
    DTO.PlanApprovalFile DownloadPlanApprovalFile(int reviewId, int planApprovalStageId);
    Task UploadPlanApprovalFileAsync(DTO.PlanApprovalFile file);
    Task UploadPlanApprovalReplacementFileAsync(DTO.PlanApprovalReplacementFile file);
    void SaveLink(DTO.ReviewFileUploadLink link);
    void DeleteLink(int reviewFileUploadLinkId);
    IEnumerable<DTO.ReviewFileUploadLink> GetFileLinks(int reviewId);
  }
}
