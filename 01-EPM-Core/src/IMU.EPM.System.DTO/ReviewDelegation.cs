using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewDelegation
  {
    public int DelegationId { get; set; }
    public string ManagerServiceNumber { get; set; }
    public string DelegateeServiceNumber { get; set; }   
    public string AddedByServiceNumber { get; set; }
    public int ReviewPeriodId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    public int ReviewDelegationTypeId { get; set; }
    public string Description { get; set; }
  }
}
