using IMU.EPM.System.BE.Bpm;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class BpmEmployeeRepo
  {
    public static BpmEmployee GetByActiveDirectoryUsername(this IBpmRepositoryAsync<BpmEmployee> repository, string adUsername)
    {
      SqlParameter adUsernameParam = new SqlParameter
      {
        ParameterName = "UserId",
        Value = adUsername
      };

      BpmEmployee employee = repository
        .DataContextAsync
        .Context.Database
        .SqlQuery<BpmEmployee>("pr_EPM_GetEmployeeByUserId @UserId", adUsernameParam)
        .ToList()
        .FirstOrDefault();

      return employee;
    }
  }
}
