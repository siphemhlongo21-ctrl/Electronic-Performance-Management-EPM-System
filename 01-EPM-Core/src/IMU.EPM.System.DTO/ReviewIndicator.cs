using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewIndicator
  {
    public int ReviewIndicatorId { get; set; }
    public int ReviewKeyPerformanceAreaId { get; set; }
    public string Indicator { get; set; }
    public string AddedByServiceNumber { get; set; }
    public int Weighting { get; set; }
    public int? MidTermScore { get; set; }
    public decimal? MidTermWeightedScore { get; set; }
    public int? FinalScore { get; set; }
    public decimal? FinalWeightedScore { get; set; }
    public DateTime DateAdded { get; set; }
  }
}
