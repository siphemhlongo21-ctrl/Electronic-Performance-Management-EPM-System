using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public class NotificationDto
  {
    public int ApplicationId
    {
      get { return Int32.Parse(ConfigurationManager.AppSettings["ApplicationId"]); }
    }
    public Notification Email { get; set; }
  }
}
