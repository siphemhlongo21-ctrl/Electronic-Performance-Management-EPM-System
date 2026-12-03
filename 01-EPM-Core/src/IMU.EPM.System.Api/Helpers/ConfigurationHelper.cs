using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace IMU.EPM.System.Api.Helpers
{
  public static class ConfigurationHelper
  {
    public static string GetAppSetting(string key)
    {
      string result = string.Empty;

      if (!string.IsNullOrWhiteSpace(key))
      {
        if (ConfigurationManager.AppSettings[key] != null)
        {
          result = ConfigurationManager.AppSettings[key];
        }
      }

      return result;
    }
  }
}