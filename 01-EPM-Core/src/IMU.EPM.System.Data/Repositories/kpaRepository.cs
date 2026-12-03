using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Pattern.Repositories;
using Repository.Pattern.Infrastructure;
namespace IMU.EPM.System.Data.Repositories
{
  public static class KpaRepository
  {
    public static IQueryable<BE.ReviewKeyPerformanceArea> GetPerformanceAreas(this IEpmRepositoryAsync<BE.ReviewKeyPerformanceArea> repository, int reviewId)
    {
      return repository.Include(a => a.ReviewIndicators).Where(a => a.ReviewId == reviewId);
    }

    public static void Update(this IEpmRepositoryAsync<BE.ReviewKeyPerformanceArea> repository, IEnumerable<BE.ReviewKeyPerformanceArea> kpas)
    {
      foreach(var kpa in kpas)
      {
        repository.Update(kpa);
      }
    }
  }
}
