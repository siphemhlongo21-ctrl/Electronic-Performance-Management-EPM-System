using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class NotificationGroupRepository
  {
    public static IQueryable<NotificationGroup> GetManagers(this IEpmRepositoryAsync<NotificationGroup> repository)
    {
      return repository.Queryable().Where(n => n.IsManager != null && n.IsManager.Value == true);
    }
    public static void AddEmployeesForNotification(this IEpmRepositoryAsync<NotificationGroup> repository, IEnumerable<BE.Drl.DrlEmployee> notificationEmployees)
    {
      if (!notificationEmployees.Any()) return;

      var NotificationGroupTypeParam = new SqlParameter
      {
        SqlDbType = SqlDbType.Structured,
        TypeName = "dbo.NotificationGroupType",
        Value = ToNotificationGroupTable(notificationEmployees),
        ParameterName = "@NotificationGroupType"
      };

      repository
       .DataContextAsync
       .Context
       .Database
       .ExecuteSqlCommand("Exec pr_AddEmployeeToNotificationGroup @NotificationGroupType", NotificationGroupTypeParam);
    }

    private static DataTable ToNotificationGroupTable(IEnumerable<BE.Drl.DrlEmployee> notificationEmployees)
    {
      var notificationTable = new DataTable();
      notificationTable.Columns.Add("ServiceNumber");
      notificationTable.Columns.Add("FirstName");
      notificationTable.Columns.Add("Surname");
      notificationTable.Columns.Add("IsManager");
      notificationTable.Columns.Add("ManagerServiceNumber");
      notificationTable.Columns.Add("Email");
      notificationTable.Columns.Add("DateEngaged");
      notificationTable.Columns.Add("TaskGrade");
      notificationTable.Columns.Add("Designation");
      notificationTable.Columns.Add("ActiveDirectoryUsername");
      
      foreach(BE.Drl.DrlEmployee notificationGroup in notificationEmployees)
      {
        notificationTable.Rows.Add(notificationGroup.ServiceNumber
          , notificationGroup.FirstName
          , notificationGroup.Surname
          , notificationGroup.IsManager
          , notificationGroup.ManagerServiceNumber
          , notificationGroup.Email
          , notificationGroup.DateEngaged
          , notificationGroup.TaskGrade
          , notificationGroup.Designation
          , notificationGroup.UserId);
      }
      return notificationTable;
    }
  }
}
