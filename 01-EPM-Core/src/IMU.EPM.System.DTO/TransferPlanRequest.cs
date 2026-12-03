using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class TransferPlanRequest
  {
    public int ReviewId { get; set; }
    public List<string> ServiceNumbers { get; set; }
    public string AddedByServiceNumber { get; set; }
    public string ManagerServiceNumber { get; set; }
    public int ReviewPeriodId { get; set; }
  }
}
