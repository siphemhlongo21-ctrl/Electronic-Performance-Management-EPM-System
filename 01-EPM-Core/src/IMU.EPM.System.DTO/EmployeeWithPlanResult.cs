using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class EmployeeWithPlanResult
  {
    public bool Exist { get; set; }
    public List<string> EmployeeNames { get; set; }
  }
}
