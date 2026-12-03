using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class EmployeeWithPlanRequest
  {
    public int PeriodId { get; set; }
    public List<string> ServiceNumbers { get; set; }
  }
}
