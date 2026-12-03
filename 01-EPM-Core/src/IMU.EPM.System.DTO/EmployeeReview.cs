using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class EmployeeReview
  {
    public int ReviewId { get; set; }
    public int PeriodId { get; set; }
    public string ServiceNumber { get; set; }
    public string FullName { get; set; }
    public string ManagerServiceNumber { get; set; }
    public int ReviewStatusId { get; set; }
    public string ReviewStatus { get; set; }
    public string AddedByServiceNumber { get; set; }
    public DateTime DateCreated { get; set; }
    public bool IsActive { get; set; }
    public bool IsLocked { get; set; }
  }

  public class PagedEmployeeReview
  {
    public int TotalResults { get; set; }
    public int FilteredResults { get; set; }
    public List<EmployeeReview> Data { get; set; }
  }
}
