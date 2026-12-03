using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class PlanCreationRequestResult
  {
    public bool Allowed { get; set; }
    public IEnumerable<string> Reasons { get; set; }

  }
}
