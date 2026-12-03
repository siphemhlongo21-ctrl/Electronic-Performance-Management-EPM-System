using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class Indicator
  {
    public int KeyPerformanceAreaId { get; set; }
    public string KeyPerformanceArea { get; set; }
    public int KeyPerformanceIndicatorId { get; set; }
    public string KeyPerformanceIndicator { get; set; }
    public int Score { get; set; }
    public int ReviewId { get; set; }
  }
}
