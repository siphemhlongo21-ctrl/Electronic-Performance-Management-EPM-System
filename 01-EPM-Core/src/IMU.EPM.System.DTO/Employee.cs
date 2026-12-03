using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class Employee
  {
    public string ServiceNumber { get; set; }
    public string FirstName { get; set; }
    public string Surname { get; set; }
    public string Department { get; set; }
    public string Designation { get; set; }
    public string TaskGrade { get; set; }
    public string ManagerServiceNumber { get; set; }
    public string Email { get; set; }
    public Nullable<DateTime> DateEngaged { get; set; }
    public bool IsManager { get; set; }
    public bool IsActive { get; set; }
    public bool RequiresCoachingReport { get; set; }
  }

  public class PagedEmployee
  {
    public int TotalResults { get; set; }
    public int FilteredResults { get; set; }
    public List<Employee> Data { get; set; }
  }
}
