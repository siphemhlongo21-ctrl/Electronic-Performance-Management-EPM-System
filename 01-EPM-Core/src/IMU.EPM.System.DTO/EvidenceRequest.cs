using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class EvidenceRequest
  {
    public int ReviewId { get; set; }
    public string Request { get; set; }
    public string Requestor { get; set; }
  }
}
