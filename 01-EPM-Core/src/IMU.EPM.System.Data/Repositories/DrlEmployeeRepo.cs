using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.Repositories
{
  public static class DrlEmployeeRepo
  {
    public static IQueryable<DrlEmployee> GetByEmployeeAndManager(this IDrlRepositoryAsync<DrlEmployee> repository, string employeeServiceNumber, string managerServiceNumber)
    {
      var employees = new [] { employeeServiceNumber, managerServiceNumber };
      return repository.Queryable().Where(e => employees.Contains(e.ServiceNumber));
    }

    public static DrlEmployee GetByServiceNumber(this IDrlRepositoryAsync<DrlEmployee> repository, string serviceNumber)
    {

      DrlEmployee drlEmployee = repository.Queryable().FirstOrDefault(e => e.ServiceNumber == serviceNumber);
     
      return drlEmployee;
    }


    public static IQueryable<DrlEmployee> GetByServiceNumber(this IDrlRepositoryAsync<DrlEmployee> repository, List<string> serviceNumbers)
    {
      return repository.Queryable().Where(e => serviceNumbers.Contains(e.ServiceNumber));
    }
    public static IEnumerable<DrlEmployee> GetByFullName(this IDrlRepositoryAsync<DrlEmployee> repository, string firstName, string surname)
    {
      SqlParameter firstNameParam = new SqlParameter
      {
        ParameterName = "@firstname",
        Value = !String.IsNullOrWhiteSpace(firstName) ? (object) firstName : DBNull.Value
      };
      SqlParameter surnameParam = new SqlParameter
      {
        ParameterName = "@surname",
        Value = !String.IsNullOrWhiteSpace(surname) ? (object) surname : DBNull.Value
      };
      return repository
              .DataContextAsync
              .Context.Database
              .SqlQuery<DrlEmployee>("pr_EPM_GetEmployeeByFullname @firstname, @surname", firstNameParam, surnameParam).ToList();      
    }

    public static IQueryable<DrlEmployee> GetDirectReports(this IDrlRepositoryAsync<DrlEmployee> repository, string serviceNumber)
    {
      IQueryable<DrlEmployee> employees = from employee in repository.Queryable()
                                          where employee.ManagerServiceNumber == serviceNumber
                                          orderby employee.FirstName, employee.Surname
                                          select employee;
                                           

      return employees;
    }

    public static IQueryable<DrlEmployee> GetDelegatedEmployees(this IDrlRepositoryAsync<DrlEmployee> repository, IEnumerable<string> delegatorServiceNumbers)
    {
      return repository.Queryable().Where(e => delegatorServiceNumbers.Contains(e.ManagerServiceNumber)).OrderBy(e => e.FirstName);
    }

    public static DrlEmployee GetEmployeeByActiveDirectoryUsername(this IDrlRepositoryAsync<DrlEmployee> repository, string activeDirectoryUsername)
    {
      SqlParameter adUsernameParam = new SqlParameter
      {
        ParameterName = "UserId",
        Value = activeDirectoryUsername
      };

      DrlEmployee employee = repository
                            .DataContextAsync
                            .Context.Database
                            .SqlQuery<DrlEmployee>("pr_EPM_GetEmployeeByActiveDirectoryUsername @UserId", adUsernameParam)
                            .ToList()
                            .FirstOrDefault();

      return employee;
    }

    public static IQueryable<DrlEmployee> GetEmployeesWithoutEmail(this IDrlRepositoryAsync<DrlEmployee> repository, IEnumerable<string> serviceNumbers)
    {

      return repository.Queryable().Where(e => serviceNumbers.Contains(e.ServiceNumber) && e.Email == null).OrderBy(e => e.FirstName);
    }

    public static IQueryable<DrlEmployee> ExtractEmployeesForNotification(this IDrlRepositoryAsync<DrlEmployee> repository)
    {
      return repository
        .DataContextAsync
        .Context
        .Database
        .SqlQuery<DrlEmployee>("pr_EPM_GetEmployeesForNotifications")
        .AsQueryable();
    }
  }
}
