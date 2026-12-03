using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class PlanApprovalReplacementFile
  {
    public int PlanApprovalFileId { get; set; }
    public int ReviewId { get; set; }
    public int PlanApprovalStageId { get; set; }
    public string FileBase64 { get; set; }
    public string FileName { get; set; }
    public string AddedBy { get; set; }
    public DateTime DateAdded { get; set; }
    public string AddedByFullName { get; set; }
  }
}
