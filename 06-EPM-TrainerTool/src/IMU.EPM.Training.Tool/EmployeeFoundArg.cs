using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.EPM.Training.Tool
{
  public class EmployeeFoundArg: EventArgs
  {
    public Employee Employee { get; set; }
  }
}