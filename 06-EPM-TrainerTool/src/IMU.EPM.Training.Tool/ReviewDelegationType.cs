using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.EPM.Training.Tool
{
  public class ReviewDelegationType
  {
    public int ReviewDelegationTypeId { get; set; }
    public string Description { get; set; }
    public string EnumDescription { get; set; }
    public virtual ICollection<Delegation> Delegations { get; set; }
  }
}