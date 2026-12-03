using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.EPM.System.Api.Models
{
  public class Attachment
  {
    public int Id { get; set; }
    public string FileName { get; set; }
    public byte[] File { get; set; }
  }
}