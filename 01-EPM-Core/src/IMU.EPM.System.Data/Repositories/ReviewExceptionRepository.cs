using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class ReviewExceptionRepository
  {
    public static IQueryable<ReviewException> GetExceptions(this IEpmRepositoryAsync<ReviewException> repository, string serviceNumber, ReviewExceptionTypeEnum reviewExceptionType, int reviewPeriodId)
    {
      var today = DateTime.Today;
      return repository
        .Queryable()
        .Where(d => !d.IsDeleted && d.ReviewExceptionTypeId == reviewExceptionType && d.ExceptionStartDate <= today && d.ExceptionEndDate >= today && d.ExceptionServiceNumber == serviceNumber && d.ReviewPeriodId == reviewPeriodId);
    }
  }
}
