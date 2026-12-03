using IMU.EPM.System.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
    public interface IEmployeeService
    {
        IEnumerable<Employee> GetDirectReports(string serviceNumber);
        IEnumerable<Employee> GetDelegatedEmployees(string serviceNumber, int reviewDelegationTypeId);
        Employee GetEmployee(string serviceNumber);
        IEnumerable<Employee> GetEmployeesForModeration(string moderatorServiceNumber, int periodId);
        IEnumerable<Employee> GetReviewEmployees(string serviceNumber, ReviewTypeEnum reviewType, int periodId);
        IEnumerable<Employee> GetReviewEmployees(string managerServiceNumber, int periodId);
        Task DelegateEmployeeAsync(DTO.ReviewDelegation delegation);
        DTO.ReviewDelegation GetDelegation(string managerServiceNumber, int reviewDelegationTypeId);
        DTO.ReviewDelegation GetCurrentDelegation(string managerServiceNumber, int reviewPeriodId, int reviewDelegationTypeId);
        List<DTO.ReviewDelegation> GetDelegations(string managerServiceNumber);
        void DeleteDelegation(string managerServiceNumber);
        PagedEmployee GetEmployeesWithoutPlans(DirectReportPlansRequest request);
        PagedEmployee GetEmployeesPendingModeration(DirectReportPlansRequest request);
        IEnumerable<Employee> GetByFullName(string firstName, string surname);
        IEnumerable<DTO.Employee> GetMyDelegators(string serviceNumber, int reviewDelegationTypeId);
        IEnumerable<DTO.Employee> GetMyDelegators(string serviceNumber);
        Task SendDelegationAlertEmailAsync(List<DTO.ReviewDelegation> delegations);
        IEnumerable<DTO.Employee> GetEmployeesToTransferPlansTo(string managerServiceNumber, int reviewPeriodId);
    }
}
