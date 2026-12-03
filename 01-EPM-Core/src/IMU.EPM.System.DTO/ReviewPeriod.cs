using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewPeriod
  {
    public int PeriodId { get; set; }
    public string Period { get; set; }
    public DateTime PlanCreationStartDate { get; set; }
    public DateTime PlanCreationEndDate { get; set; }
    public DateTime MidTermReviewStartDate { get; set; }
    public DateTime MidTermReviewEndDate { get; set; }
    public DateTime FinalReviewStartDate { get; set; }
    public DateTime FinalReviewEndDate { get; set; }
    public string AddedByServiceNumber { get; set; }
    public DateTime DateAdded { get; set; }
    public bool Active { get; set; }
  }
}
