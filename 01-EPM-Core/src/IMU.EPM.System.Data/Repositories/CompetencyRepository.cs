using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Interfaces;
namespace IMU.EPM.System.Data.Repositories
{
  public static class CompetencyRepository
  {
    public static IQueryable<Competency> GetCompitencies(this IEpmRepositoryAsync<Competency> repository, int reviewId)
    {
      return repository.Queryable().Where(c => c.ReviewId == reviewId);
    }

    public static BE.Competency GetCompitency(this IEpmRepositoryAsync<Competency> repository, int competenyId)
    {
      return repository.Queryable().FirstOrDefault(c => c.CompetencyId == competenyId);
    }
       
  }
}
