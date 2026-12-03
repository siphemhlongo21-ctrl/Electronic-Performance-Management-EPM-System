using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class PeriodRepository
  {
    public static IQueryable<ReviewPeriod> GetReviewPeriods(this IEpmRepositoryAsync<ReviewPeriod> repository)
    {
      return repository.Queryable();
    }

    public static ReviewPeriod GetActiveReviewPeriod(this IEpmRepositoryAsync<ReviewPeriod> repository)
    {
      return repository.Queryable().FirstOrDefault(p => p.Active);
    }
  }
}
