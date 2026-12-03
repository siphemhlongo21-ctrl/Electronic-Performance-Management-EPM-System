using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Interfaces;
namespace IMU.EPM.System.Data.Repositories
{
  public static class LearningPlanReepository
  {
    public static IQueryable<ReviewLearningPlan> GetLearningPlans(this IEpmRepositoryAsync<ReviewLearningPlan> repository, int reviewId)
    {
      return repository.Queryable().Where(x => x.ReviewId == reviewId);
    }
  }
}
