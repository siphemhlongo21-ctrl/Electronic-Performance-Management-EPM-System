using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace IMU.EPM.System.Api.Models
{
  public class Mail
  {
    public int ApplicationId
    {
      get { return Int32.Parse(ConfigurationManager.AppSettings["ApplicationId"]); }
    }
    public Email Email { get; set; }
  }
}