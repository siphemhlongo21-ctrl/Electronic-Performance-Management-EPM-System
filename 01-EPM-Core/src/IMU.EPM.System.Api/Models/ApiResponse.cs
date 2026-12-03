using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace IMU.EPM.System.Api.Models
{
  public class ApiResponse
  {
    public string  Version { get; set; }
    public HttpStatusCode StatusCode { get; set; }
    public IEnumerable<string> ErrorMessages { get; set; }
    public object Result { get; set; }
    public DateTime TimeStamp { get; set; }
    public long? Size { get; set; }
   
  }
}