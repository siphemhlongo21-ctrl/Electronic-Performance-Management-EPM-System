using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Mail;

namespace IMU.EPM.Training.Tool
{
  public static class Mail
  {
    public static bool Valid(string email)
    {
      if (String.IsNullOrWhiteSpace(email)) return false;
      var valid = true;
      try
      {
        var address = new MailAddress(email);
      }
      catch
      {
        valid = false;
      }
      return valid;
    }
  }
}