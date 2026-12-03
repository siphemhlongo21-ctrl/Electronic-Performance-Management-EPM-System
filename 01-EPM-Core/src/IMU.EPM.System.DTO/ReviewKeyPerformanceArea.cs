using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewKeyPerformanceArea
  {
    public int ReviewKeyPerformanceAreaId { get; set; }
    public int ReviewId { get; set; }
    public string KeyPerformanceArea { get; set; }
    public string ManagerComment { get; set; }
    public string ModeratorComment { get; set; }
    public IEnumerable<ReviewIndicator> ReviewIndicators { get; set; }   
    public string AddedByServiceNumber { get; set; }
    public DateTime DateAdded { get; set; }
    public int? Weighting { get; set; }
  }
}
