using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public class Attachment
  {
    public int Id { get; set; }
    public string FileName { get; set; }
    public byte[] File { get; set; }
  }
}
