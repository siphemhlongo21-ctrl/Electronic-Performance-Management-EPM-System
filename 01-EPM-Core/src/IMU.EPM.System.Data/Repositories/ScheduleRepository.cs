using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class ScheduleRepository
  {
    public static IQueryable<BE.Schedule> GetClashingMeetings(this IEpmRepositoryAsync<BE.Schedule> repository, string serviceNumber, DateTime startTime, DateTime endTime)
  {
    return repository
      .Queryable()
      .Where(s => (s.ServiceNumber == serviceNumber || s.ManagerServiceNumber == serviceNumber) && !s.IsDeleted && s.ReviewPeriod.Active
      && s.DateFrom < endTime && s.DateTo > startTime);
  }
    public static IQueryable<BE.Schedule> GetClashingMeetings(this IEpmRepositoryAsync<BE.Schedule> repository, string serviceNumber, DateTime startTime, DateTime endTime , int excludingScheduleId)
    {
      return repository
        .Queryable()
        .Where(s => (s.ServiceNumber == serviceNumber || s.ManagerServiceNumber == serviceNumber) && !s.IsDeleted && s.ReviewPeriod.Active
        && s.DateFrom < endTime && s.DateTo > startTime && s.ScheduleId != excludingScheduleId);
    }
  }
}
