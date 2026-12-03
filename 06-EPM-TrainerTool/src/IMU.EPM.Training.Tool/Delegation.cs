using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.EPM.Training.Tool
{
  public class Delegation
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
    public DateTime LastUpdated { get; set; }
    public DateTime DateAdded { get; set; }
    public virtual ReviewDelegationType ReviewDelegationType { get; set; }
    public virtual ReviewPeriod ReviewPeriod { get; set; }
  }
}