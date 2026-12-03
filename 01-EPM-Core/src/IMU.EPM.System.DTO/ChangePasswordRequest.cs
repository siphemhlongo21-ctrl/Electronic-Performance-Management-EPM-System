using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ChangePasswordRequest
  {
    public string ServiceNumber { get; set; }
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
  }
}
