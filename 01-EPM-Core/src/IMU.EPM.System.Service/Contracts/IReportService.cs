using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
  public interface IReportService
  {
    byte[] FinalScoreSumaryReport(int reviewId);
    byte[] FullReport(int reviewId);
  }
}
