using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewException
  {
    public int ReviewExceptionId { get; set; }
    public string ExceptionServiceNumber { get; set; }
    public string FullNameExceptionEmployee { get; set; }
    public string AddedByServiceNumber { get; set; }
    public string FullNameAddedByPerson { get; set; }
    public DateTime DateAdded { get; set; }
    public DateTime ExceptionStartDate { get; set; }
    public DateTime ExceptionEndDate { get; set; }
    public int ReviewPeriodId { get; set; }
    public string Period { get; set; }
    public int ReviewExceptionTypeId { get; set; }
    public string ReviewStage { get; set; }

  }

  public class ReviewExceptionView
  {
    public int TotalResults { get; set; }
    public int FilteredResults { get; set; }
    public List<ReviewException> Data { get; set; }
  }
}
