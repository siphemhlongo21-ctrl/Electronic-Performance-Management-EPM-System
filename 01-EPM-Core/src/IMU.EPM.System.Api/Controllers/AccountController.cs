using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using IMU.EPM.System.Service.Contracts;
using IMU.EPM.System.DTO;
using IMU.EPM.System.BE.Bpm;
using System.Threading.Tasks;
using System.Threading;
using System.Web.Http.Cors;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.Api.Filters;
using System.Reflection;
using System.Security.Principal;

namespace IMU.EPM.System.Api.Controllers
{
  //[EpmAuthorization]
  [RoutePrefix("api/account")]
  public class AccountController : ApiController
  {
    private readonly ISecurityService _securityService;
    public AccountController(ISecurityService securityService)
    {
      _securityService = securityService;
    }
                
    [Route("administrators")]
    [HttpGet]
    //[EpmAuthorization(Roles = "Admin")]
    public IHttpActionResult GetAdministrators()
    {
      IEnumerable<Employee> administrators = _securityService.GetAdministrators();
      return Ok(administrators);
    }

    //[EpmAuthorization]
    [Route("administrator")]
    [HttpPost]
    public async Task<IHttpActionResult> AddAdministrator(DTO.UserRoleRequest request)
    {
      if (request == null) return BadRequest();
      request.AdminServiceNumber = User.Identity.Name;
      await _securityService.AddUserToAdministratorsAsync(request);

      return Ok();
    }

    //[EpmAuthorization]
    [Route("administrator/remove")]
    [HttpPost]
    public async Task<IHttpActionResult> RemoveAdministrator(DTO.UserRoleRequest request)
    {
      if (request == null) return BadRequest();
      request.AdminServiceNumber = User.Identity.Name;
      await _securityService.RemoveUserFromAdministrators(request);

      return Ok();
    }

    [AllowAnonymous]
    [Route("serviceNumber")]
    [HttpPost]
    public IHttpActionResult ServiceNumber([FromBody] string token)
    {
      if (String.IsNullOrWhiteSpace(token)) return BadRequest();

      string serviceNumber = _securityService.GetDecryptedUsername(token);

      return Ok(serviceNumber);
    }

    [AllowAnonymous]
    [Route("activate")]
    [HttpPost]
    public async Task<IHttpActionResult> Activation(AccountActivationRequest request)
    {
      if (request == null) return BadRequest();
      if (string.IsNullOrWhiteSpace(request.Token)) return BadRequest();
      string serviceNumber =   _securityService.GetDecryptedUsername(request.Token);

      await _securityService.ActivateAccountAsync(serviceNumber);

      return Ok();
    }

    [AllowAnonymous]
    [Route("authenticate")]
    [HttpPost]
    public async Task<IHttpActionResult> Authenticate(EpmUser user)
    {
      if (user == null) return BadRequest();

      if (!await _securityService.AuthenticateAsync(user.ServiceNumber, user.Password))
      {
        return BadRequest("Incorrect service number or password");
      }

      user = _securityService.GetUserByServiceNumber(user.ServiceNumber);

      return Ok(user);
    }

    //[EpmAuthorization]
    [Route("changepassword")]
    [HttpPost]
    public async Task<IHttpActionResult> ChangePassword(ChangePasswordRequest request)
    {
      if (request == null) return BadRequest();

      await _securityService.ChangePasswordAsync(request);

      return Ok();
    }

    [AllowAnonymous]
    [Route("forgotpassword")]
    [HttpPost]
    public async Task<IHttpActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
      if (request == null) return BadRequest();

      await _securityService.ForgotPasswordAsync(request);

      return Ok();
    }

    [AllowAnonymous]
    [Route("register")]
    [HttpPost]
    public async Task<IHttpActionResult> Register(EpmUser user)
    {
      if (user == null) return BadRequest();
      
      user.IsActive = false;
      await _securityService.RegisterAsync(user, true);

      user = _securityService.GetUserByServiceNumber(user.ServiceNumber);

      return Ok(user);
    }
  }
}
