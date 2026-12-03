using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class EpmUser
  {
    public int UserId { get; set; }
    public string ActiveDirectoryUsername { get; set; }
    public string FirstName { get; set; }
    public string Surname { get; set; }
    public string ServiceNumber { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
    public string Token { get; set; }
    public string ManagerToken { get; set; }
    public bool IsManager { get; set; }
    public bool IsDelegated { get; set; }
    public string Claims { get; set; }
    public bool IsActive { get; set; }
  }
}
