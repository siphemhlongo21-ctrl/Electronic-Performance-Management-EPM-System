using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.EPM.Training.Tool
{
  public class ReviewException
  {
    public int ReviewExceptionId { get; set; }
    public string ExceptionServiceNumber { get; set; }
    public string AddedByServiceNumber { get; set; }
    public DateTime DateAdded { get; set; }
    public DateTime ExceptionStartDate { get; set; }
    public DateTime ExceptionEndDate { get; set; }
    public int ReviewPeriodId { get; set; }
    public int ReviewExceptionTypeId { get; set; }
    public bool IsDeleted { get; set; }
    public virtual ReviewPeriod ReviewPeriod { get; set; }
    public virtual ReviewExceptionType ReviewExceptionType { get; set; }
  }
}