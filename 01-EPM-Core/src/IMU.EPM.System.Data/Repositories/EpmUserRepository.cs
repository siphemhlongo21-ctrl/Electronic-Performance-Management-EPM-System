using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class EpmUserRepository
  {
    public static BE.EpmUser Authenticate(this IEpmRepositoryAsync<BE.EpmUser> repository, string serviceNumber, string hashedPassword)
    {
      return repository
        .Include(u => u.EpmUserRoles)
        .FirstOrDefault(u => u.ServiceNumber == serviceNumber && u.PasswordHash == hashedPassword);
    }

    public static BE.EpmUser GetUser(this IEpmRepositoryAsync<BE.EpmUser> repository, string serviceNumber)
    {
      return repository
        .Include(u => u.EpmUserRoles)
        .FirstOrDefault(u => u.ServiceNumber == serviceNumber);
    }
  }
}
