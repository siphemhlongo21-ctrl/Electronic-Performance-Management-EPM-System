using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ScheduleDTO
  {
    public int ScheduleId { get; set; }
    public string ServiceNumber { get; set; }
    public string EmployeeFullName { get; set; }
    public string ManagerServiceNumber { get; set; }
    public string ManagerFullName { get; set; }
    public int ReviewPeriodId { get; set; }
    public string Location { get; set; }
    public string Title { get; set; }
    public string Notification { get; set; }
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    public DateTime DateScheduled { get; set; }
    public bool IsDeleted { get; set; }
  }
}
