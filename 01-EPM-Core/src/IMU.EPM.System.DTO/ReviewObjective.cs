using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewObjective
  {
    public int ReviewObjectiveId { get; set; }
    public int ReviewId { get; set; }   
    public string AddedByServiceNumber { get; set; }
    public DateTime DateAdded { get; set; }   
    public string DepartmentObjective { get; set; }
    public string JobObjective { get; set; }

  }
}
