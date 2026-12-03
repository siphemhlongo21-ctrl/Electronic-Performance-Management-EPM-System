using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class PlanCompleteResult
  {
    public bool Complete { get; set; }
    public List<string> Issues { get; set; }
  }
}
