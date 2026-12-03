using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class Competency
  {
    public int CompetencyId { get; set; }
    public string PerformanceStandard { get; set; }
    public string ReviewCompetency { get; set; }
    public string Remark { get; set; }
    public int ReviewId { get; set; }
    public string AddedByServiceNumber { get; set; }
    public DateTime DateAdded { get; set; }
  }
}
