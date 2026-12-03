using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class Review
  {
    public int ReviewId { get; set; }
    public int PeriodId { get; set; }
    public string ServiceNumber { get; set; }
    public string ManagerServiceNumber { get; set; }
    public string ModeratorServiceNumber { get; set; }
    public int ReviewStatusId { get; set; }
    public string AddedByServiceNumber { get; set; }
    public DateTime DateCreated { get; set; }
    public bool IsLocked { get; set; }
  }
}
