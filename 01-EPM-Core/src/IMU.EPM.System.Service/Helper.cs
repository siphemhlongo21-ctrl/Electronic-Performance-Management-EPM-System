using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public static class Helper
  {
    public static string ToPascalCase(string value)
    {
      if (String.IsNullOrWhiteSpace(value)) return value;

      if (value.Length == 1) return value;

      return value.Substring(0,1).ToUpper() + value.Substring(1).ToLower();
    }

    public static bool ValidEmail(string emailAddress)
    {     
      bool valid = true;
      try
      {
        var mailAddress = new MailAddress(emailAddress);
      }
      catch (Exception)
      {
        valid = false;        
      }
      return valid;
    }
  }
}
