using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.NotificationService
{
  public static class Helper
  {
    public static string ToCamelCase(string value)
    {
      if (String.IsNullOrWhiteSpace(value)) return value;

      if (value.Length == 1) return value;

      return value.Substring(0, 1).ToUpper() + value.Substring(1).ToLower();
    }
  }
}
