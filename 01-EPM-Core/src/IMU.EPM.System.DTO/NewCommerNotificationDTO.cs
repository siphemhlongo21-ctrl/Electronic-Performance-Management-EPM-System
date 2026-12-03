using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class NewCommerNotificationDTO
  {
    public int NewCommerNotificationId { get; set; }
    public string Notification { get; set; }
    public string ManagerServiceNumber { get; set; }
    public string EmployeeServiceNumber { get; set; }
    public string EmployeeFullName { get; set; }
    public bool Deleted { get; set; }
    public DateTime DateCreated { get; set; }
    public bool Relayed { get; set; }
    public int ReviewPeriodId { get; set; }   
    public string RelayedToServiceNumber { get; set; }    
    public Nullable<DateTime> DateRelayed { get; set; }
  }

  public class NewCommerNotificationView
  {
    public int TotalResults { get; set; }
    public int FilteredResults { get; set; }
    public List<NewCommerNotificationDTO> Data { get; set; }
  }
}
