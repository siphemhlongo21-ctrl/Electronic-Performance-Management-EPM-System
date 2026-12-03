using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Interfaces;

namespace IMU.EPM.System.Data.Repositories
{
  public static class ReviewDelegationRepository
  {
    public static IQueryable<ReviewDelegation> GetMyDelegators(this IEpmRepositoryAsync<ReviewDelegation> repository, string serviceNumber, ReviewDelegationTypeEnum reviewDelegationType)
    {
      var today = DateTime.Today;
      return repository
        .Queryable()
        .Where(d => d.IsActive == true && d.DelegateeServiceNumber == serviceNumber && d.ReviewPeriod.Active && d.StartDate <= today && d.EndDate >= today && d.ReviewDelegationTypeId == reviewDelegationType);
    }

    public static IQueryable<ReviewDelegation> GetMyDelegators(this IEpmRepositoryAsync<ReviewDelegation> repository, string serviceNumber)
    {
      var today = DateTime.Today;
      return repository
        .Queryable()
        .Where(d => d.IsActive == true && d.DelegateeServiceNumber == serviceNumber && d.ReviewPeriod.Active && d.StartDate <= today && d.EndDate >= today);
    }

    public static IQueryable<ReviewDelegation> GetMyDelegations(this IEpmRepositoryAsync<ReviewDelegation> repository, string managerServiceNumber, ReviewDelegationTypeEnum reviewDelegationType)
    {
      var today = DateTime.Today;
      return repository
        .Include(x => x.ReviewDelegationType)
        .Where(d => d.IsActive == true && d.ManagerServiceNumber == managerServiceNumber && d.ReviewPeriod.Active && d.StartDate <= today && d.EndDate >= today && d.ReviewDelegationTypeId == reviewDelegationType);
    }
  }
}
