using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace IMU.EPM.Training.Tool.Data
{
  public class Data
  {
    public Employee GetEmployeeByServiceNumber(string serviceNumber)
    {
      var serviceNumberParameter = new SqlParameter
      {
        Value = serviceNumber,
        SqlDbType = System.Data.SqlDbType.VarChar,
        ParameterName = "@ServiceNumber"
      };

      using(var drlContext =  new DrlDataContext())
      {
        return drlContext.Employees.FirstOrDefault(e => e.ServiceNumber == serviceNumber);
      }
    }

    public  IQueryable<Employee> GetEmployeeByFullName(string firstName, string surname)
    {
      SqlParameter firstNameParam = new SqlParameter
      {
        ParameterName = "@firstname",
        Value = !String.IsNullOrWhiteSpace(firstName) ? (object)firstName : DBNull.Value
      };
      SqlParameter surnameParam = new SqlParameter
      {
        ParameterName = "@surname",
        Value = !String.IsNullOrWhiteSpace(surname) ? (object)surname : DBNull.Value
      };
            
      var drlContext = new DrlDataContext();
      IQueryable<Employee> employeeQuery =  drlContext.Database
              .SqlQuery<Employee>("pr_EPM_GetEmployeeByFullname @firstname, @surname", firstNameParam, surnameParam)
              .AsQueryable();

        return employeeQuery;
      
      
    }

    public void UpdateEmployee(Employee employee)
    {
      using (var drlContext = new DrlDataContext())
      {
        drlContext.Employees.Attach(employee);
        drlContext.Entry(employee).State = System.Data.Entity.EntityState.Modified;
        drlContext.SaveChanges();
      }
    }

    public EpmUser GetUser(string serviceNumber)
    {
      using (var dataContext = new EpmDataContext())
      {
        return dataContext.EpmUsers.FirstOrDefault(u => u.ServiceNumber == serviceNumber);
      }
      
    }

    public void ActivateUser(EpmUser user)
    {
      user.IsActive = true;
      using (var dataContext = new EpmDataContext())
      {
        dataContext.EpmUsers.Attach(user);
        dataContext.Entry(user).State = System.Data.Entity.EntityState.Modified;
        dataContext.SaveChanges();
      }
    }

    public void RemoveMyDelegatee(string managerServiceNumber)
    {
      using (var dataContext = new EpmDataContext())
      {
        IQueryable<Delegation> myDelegations = dataContext
          .Delegations
          .Where(d => d.ManagerServiceNumber == managerServiceNumber && d.IsActive);

        foreach(Delegation delegation in myDelegations)
        {
          delegation.IsActive = false;
          dataContext.Delegations.Attach(delegation);
          dataContext.Entry(delegation).State = System.Data.Entity.EntityState.Modified;
        }        
        dataContext.SaveChanges();
      }
    }

    public void AddMyDelegatee(string managerServiceNumber, string delegateeServiceNumber, List<int> delegationTypeIds)
    {
      using (var dataContext = new EpmDataContext())
      {
        ReviewPeriod period = dataContext.ReviewPeriods.FirstOrDefault(x => x.Active);
        if (period == null) return;
        foreach(int delegationTypeId in delegationTypeIds)
        {
          var delegation = new Delegation
          {
            AddedByServiceNumber = managerServiceNumber,
            ManagerServiceNumber = managerServiceNumber,
            DelegateeServiceNumber = delegateeServiceNumber,
            ReviewPeriodId = period.ReviewPeriodId,
            StartDate = DateTime.Today.AddDays(-1),
            EndDate = DateTime.Today.AddDays(7),
            LastUpdated = DateTime.Now,
            IsActive = true,
            ReviewDelegationTypeId = delegationTypeId,
            DateAdded = DateTime.Now
          };
          dataContext.Delegations.Attach(delegation);
          dataContext.Entry(delegation).State = System.Data.Entity.EntityState.Added;
        }
        dataContext.SaveChanges();
      }
    }

    public void DeleteMyPlan(string serviceNumber)
    {    
      using (var dataContext = new EpmDataContext())
      {
        ReviewPeriod activePeriod = dataContext.ReviewPeriods.FirstOrDefault(p => p.Active);
        if (activePeriod == null) return;

        SqlParameter serviceNumberParam = new SqlParameter
        {
          ParameterName = "@ServiceNumber",
          Value = serviceNumber
        };
        SqlParameter reviewPeriodIdParam = new SqlParameter
        {
          ParameterName = "@ReviewperiodId",
          Value = activePeriod.ReviewPeriodId
        };
        dataContext.Database.ExecuteSqlCommand("pr_DeleteMyPlan @ServiceNumber, @ReviewperiodId", serviceNumberParam, reviewPeriodIdParam); 
      }
    }
    public void DeleteAllPlans()
    {
      using(var dataContext = new EpmDataContext())
      {
        dataContext.Database.ExecuteSqlCommand("pr_DeleteAllPlans"); 
      }
    }

    public void DeleteMyExceptions(string serviceNumber)
    {
      using (var dataContext = new EpmDataContext())
      {
        List<ReviewException> myExceptions = dataContext
          .ReviewExceptions
          .Where(e => e.ExceptionServiceNumber == serviceNumber && !e.IsDeleted).ToList();
        myExceptions.ForEach(ex => {
          ex.IsDeleted = true;
          dataContext.ReviewExceptions.Attach(ex);
          dataContext.Entry(ex).State = System.Data.Entity.EntityState.Modified;
        });
        dataContext.SaveChanges();
      }
    }

    public void AddMyExceptions(string serviceNumber)
    {
      using (var dataContext = new EpmDataContext())
      {
        ReviewPeriod activePeriod = dataContext.ReviewPeriods.FirstOrDefault(p => p.Active);
        if (activePeriod == null) return;
        List<ReviewExceptionType> exceptionTypes = dataContext.ReviewExceptionTypes.ToList();
        foreach(ReviewExceptionType exceptionType in exceptionTypes)
        {
          var exception = new ReviewException
          {
            ReviewExceptionTypeId = exceptionType.ReviewExceptionTypeId,
            ExceptionServiceNumber = serviceNumber,
            AddedByServiceNumber = serviceNumber,
            ReviewPeriodId = activePeriod.ReviewPeriodId,
            DateAdded = DateTime.Now,
            ExceptionStartDate = DateTime.Today.AddDays(-1),
            ExceptionEndDate = DateTime.Today.AddDays(31),
            IsDeleted = false
          };
          dataContext.ReviewExceptions.Attach(exception);
          dataContext.Entry(exception).State = System.Data.Entity.EntityState.Added;
        }        
        dataContext.SaveChanges();
      }
    }
  }
}