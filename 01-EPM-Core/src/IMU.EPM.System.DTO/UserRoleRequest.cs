using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class UserRoleRequest
  {
    public string AdminServiceNumber { get; set; }
    public string UserServiceNumber { get; set; }
    public string ActiveDirectoryUsername { get; set; }


  }
}
