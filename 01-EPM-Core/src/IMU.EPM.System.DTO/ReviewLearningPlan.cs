using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewLearningPlan
  {
    public int LearningPlanId { get; set; }
    public string SkillsPerformanceGap { get; set; }
    public string OutcomeExpected { get; set; }
    public string TrainingDevelopmentActivity { get; set; }
    public string ModeOfDelivery { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string OpportunityCreated { get; set; }
    public string SupportPerson { get; set; }
    public string AddedByServiceNumber { get; set; }
    public DateTime DateAdded { get; set; }
    public int ReviewId { get; set; }
  }
}
