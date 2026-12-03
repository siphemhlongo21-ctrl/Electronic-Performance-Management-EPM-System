using IMU.EPM.System.Api.Filters;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace IMU.EPM.System.Api.Controllers
{

    [RoutePrefix("api/employee")]
    //[EpmAuthorization]
    public class EmployeeController : ApiController
    {
        private readonly IEmployeeService _employeeService;
        private readonly ISecurityService _securityService;
        public EmployeeController(IEmployeeService employeeService
          , ISecurityService securityService)
        {
            _employeeService = employeeService;
            _securityService = securityService;
        }


        [Route("directreports/{serviceNumber}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetDirectReports(string serviceNumber)
        {
            if (string.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
            IEnumerable<Employee> employees = await Task.Run(() => _employeeService.GetDirectReports(serviceNumber));
            return Ok(employees);
        }

        [Route("reviewemployees/{serviceNumber}/{reviewType:int}/{periodId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> ReviewEmployees(string serviceNumber, int reviewType, int periodId)
        {
            if (string.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
            if (!Enum.IsDefined(typeof(ReviewTypeEnum), reviewType)) return BadRequest();
            IEnumerable<Employee> employees = await Task.Run(() => _employeeService.GetReviewEmployees(serviceNumber, (ReviewTypeEnum)reviewType, periodId));
            return Ok(employees);
        }

        [Route("reviewemployees/{managerServiceNumber}/period/{periodId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> ReviewEmployees(string managerServiceNumber, int periodId)
        {
            if (string.IsNullOrWhiteSpace(managerServiceNumber)) return BadRequest();
            IEnumerable<Employee> employees = await Task.Run(() => _employeeService.GetReviewEmployees(managerServiceNumber, periodId));
            return Ok(employees);
        }

        [Route("delegated/{serviceNumber}/{reviewDelegationTypeId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetDelegatedEmployees(string serviceNumber, int reviewDelegationTypeId)
        {
            if (string.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
            IEnumerable<Employee> employees = await Task.Run(() => _employeeService.GetDelegatedEmployees(serviceNumber, reviewDelegationTypeId));

            return Ok(employees);
        }

        [Route("delegatee/{managerServiceNumber}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetDelegatee(string managerServiceNumber)
        {
            if (string.IsNullOrWhiteSpace(managerServiceNumber)) return BadRequest();
            List<ReviewDelegation> delegations = await Task.Run(() => _employeeService.GetDelegations(managerServiceNumber));
            return Ok(delegations);
        }

        [Route("delegatee/{managerServiceNumber}/{reviewPeriodId:int}/{reviewDelegationTypeId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetCurrentDelegatee(string managerServiceNumber, int reviewPeriodId, int reviewDelegationTypeId)
        {
            if (string.IsNullOrWhiteSpace(managerServiceNumber)) return BadRequest();
            ReviewDelegation delegatee = await Task.Run(() => _employeeService.GetCurrentDelegation(managerServiceNumber, reviewPeriodId, reviewDelegationTypeId));
            return Ok(delegatee);
        }

        [Route("delegatee/{managerServiceNumber}/{reviewDelegationTypeId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetDelegatee(string managerServiceNumber, int reviewDelegationTypeId)
        {
            if (string.IsNullOrWhiteSpace(managerServiceNumber)) return BadRequest();
            ReviewDelegation delegatee = await Task.Run(() => _employeeService.GetDelegation(managerServiceNumber, reviewDelegationTypeId));
            return Ok(delegatee);
        }

        [Route("delegators/{serviceNumber}/{reviewDelegationTypeId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> Delegators(string serviceNumber, int reviewDelegationTypeId)
        {
            if (string.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
            IEnumerable<Employee> delegators = await Task.Run(() => _employeeService.GetMyDelegators(serviceNumber, reviewDelegationTypeId));
            return Ok(delegators);
        }


        [Route("delegators/{serviceNumber}")]
        [HttpGet]
        public async Task<IHttpActionResult> Delegators(string serviceNumber)
        {
            if (string.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
            IEnumerable<Employee> delegators = await Task.Run(() => _employeeService.GetMyDelegators(serviceNumber));
            return Ok(delegators);
        }

        [Route("search")]
        [HttpPost]
        public async Task<IHttpActionResult> GetEmployeeByFullName(EmployeeFullNameSearchRequest request)
        {
            if (request == null) return BadRequest();
            if (string.IsNullOrWhiteSpace(request.FirstName) && String.IsNullOrWhiteSpace(request.Surname)) return BadRequest();
            IEnumerable<Employee> employees = await Task.Run(() => _employeeService.GetByFullName(request.FirstName, request.Surname).ToList());
            return Ok(employees);
        }

        [Route("delegation/{managerServiceNumber}/delete")]
        [HttpDelete]
        public async Task<IHttpActionResult> DeleteDelegatee(string managerServiceNumber)
        {
            await Task.Run(() => _employeeService.DeleteDelegation(managerServiceNumber));
            return Ok();
        }

        [Route("delegate")]
        [HttpPost]
        public async Task<IHttpActionResult> Delegate(List<ReviewDelegation> delegations)
        {
            if (delegations == null || delegations.Count == 0) return BadRequest();
            foreach (ReviewDelegation delegation in delegations)
            {
                delegation.ManagerServiceNumber = User.Identity.Name;
                delegation.AddedByServiceNumber = User.Identity.Name;
                await _employeeService.DelegateEmployeeAsync(delegation);
            }
            if (delegations.Any(x => x.DelegationId > 0))
            {
                if (delegations.Any(x => x.DelegationId == 0))
                {
                    await _employeeService.SendDelegationAlertEmailAsync(delegations.Where(x => x.DelegationId == 0).ToList());
                }
            }
            else
            {
                await _employeeService.SendDelegationAlertEmailAsync(delegations.ToList());
            }
            return Ok();
        }

        [Route("{serviceNumber}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetEmployee(string serviceNumber)
        {
            if (string.IsNullOrWhiteSpace(serviceNumber)) return BadRequest();
            Employee employee = await Task.Run(() => _employeeService.GetEmployee(serviceNumber));
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        [Route("withoutplans")]
        [HttpPost]
        public async Task<IHttpActionResult> GetEmployeesWithoutPlans(DirectReportPlansRequest request)
        {
            if (request == null) return BadRequest();
            PagedEmployee employeesWithoutPlans = await Task.Run(() => _employeeService.GetEmployeesWithoutPlans(request));
            return Ok(employeesWithoutPlans);
        }

        [Route("pendingmoderation")]
        [HttpPost]
        public async Task<IHttpActionResult> GetEmployeesPendingModeration(DirectReportPlansRequest request)
        {
            if (request == null) return BadRequest();
            PagedEmployee employeesPendingModeration = await Task.Run(() => _employeeService.GetEmployeesPendingModeration(request));
            return Ok(employeesPendingModeration);
        }

        [Route("transfer/{managerServiceNumber}/{reviewPeriodId:int}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetEmployeesForTransfer(string managerServiceNumber, int reviewPeriodId)
        {
            if (string.IsNullOrWhiteSpace(managerServiceNumber)) return BadRequest();
            IEnumerable<Employee> employeesForTransfer = await Task.Run(() => _employeeService.GetEmployeesToTransferPlansTo(managerServiceNumber, reviewPeriodId));

            return Ok(employeesForTransfer);
        }  
    }
}
