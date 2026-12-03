using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Text = System.Text;
namespace IMU.EPM.System.Api.Helpers
{
  public class Converter
  {
    public static string ToBase64(Guid id)
    {
      var byteId = Text.Encoding.UTF8.GetBytes(id.ToString());
      return Convert.ToBase64String(byteId);
    }

    public static Guid FromBase64(string idBase64)
    {
      var byteId = Convert.FromBase64String(idBase64);
      var stringId = Text.Encoding.UTF8.GetString(byteId);
      return Guid.Parse(stringId);
    }
  }
}