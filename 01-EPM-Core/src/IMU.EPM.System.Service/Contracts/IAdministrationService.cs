using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
  public interface IAdministrationService
  {
    void SavePeriod(DTO.ReviewPeriod period);
    Task SaveExceptionAsync(DTO.ReviewException exception);
    DTO.ReviewExceptionView GetExceptions(int start, int numberOfRecords);
    Task DeleteExceptionAsync(DTO.ReviewException exception);
    IEnumerable<DTO.ReviewExceptionType> GetExceptionTypes();
  }
}
