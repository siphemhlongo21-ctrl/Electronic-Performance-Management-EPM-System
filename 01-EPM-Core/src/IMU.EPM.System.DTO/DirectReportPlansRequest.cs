using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class DirectReportPlansRequest
  {
    public int PeriodId { get; set; }
    public string ServiceNumber { get; set; }
    public int Start { get; set; }
    public int NumberOfRecords { get; set; }
  }
}
