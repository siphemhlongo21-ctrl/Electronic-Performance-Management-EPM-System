using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class ObjectiveRepository
  {
    public static ReviewObjective GetReviewObjective(this IEpmRepositoryAsync<ReviewObjective> repository, int reviewId)
    {
      ReviewObjective reviewObjective = repository.Queryable().FirstOrDefault(r => r.ReviewId == reviewId);
      return reviewObjective;
    }
  }
}
