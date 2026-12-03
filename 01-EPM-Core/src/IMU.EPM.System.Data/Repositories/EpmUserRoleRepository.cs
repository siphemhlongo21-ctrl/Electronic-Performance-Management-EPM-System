using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class EpmUserRoleRepository
  {
    public static IQueryable<BE.EpmUserRole> GetUserRoles(this IEpmRepositoryAsync<BE.EpmUserRole> repository, int userId)
    {
      return repository
        .Include(u => u.EpmRole)
        .Where(u => u.UserId == userId);
    }
  }
}
