using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewApproval
  {
    public int ReviewApprovalId { get; set; }
    public int ReviewId { get; set; }
    public int ReviewStatusId { get; set; }
    public bool Approved { get; set; }
    public DateTime DateOfApproval { get; set; }
    public string ApproverServiceNumber { get; set; }
    public string Comment { get; set; }

  }
}
