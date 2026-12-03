using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class KpiRepository
  {
    public static IQueryable<ReviewIndicator> GetIndicators(this IEpmRepositoryAsync<ReviewIndicator> repository, int keyPerformanceAreaId)
    {
      return repository.Queryable().Where(x => x.ReviewKeyPerformanceAreaId == keyPerformanceAreaId);
    }

    public static void DeleteKpis(this IEpmRepositoryAsync<ReviewIndicator> repository, int keyPerformanceAreaId)
    {
      IEnumerable<ReviewIndicator> indicatorsToDelete = GetIndicators(repository, keyPerformanceAreaId).ToList();
      if (!indicatorsToDelete.Any()) return;

      foreach(var indicator in indicatorsToDelete)
      {
        repository.Delete(indicator);
      }
    }

    public static void Update(this IEpmRepositoryAsync<BE.ReviewIndicator> repository, IEnumerable<BE.ReviewIndicator> kpis)
    {
      foreach (var kpi in kpis)
      {
        repository.Update(kpi);
      }
    }
  }
}
