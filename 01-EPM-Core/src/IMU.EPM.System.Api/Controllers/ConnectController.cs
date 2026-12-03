using IMU.EPM.System.Api.Helpers;
using IMU.EPM.System.Api.Models.Authorization;
using IMU.EPM.System.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace IMU.EPM.System.Api.Controllers
{
    [AllowAnonymous]
    [RoutePrefix("connect")]
    public class ConnectController : ApiController
    {
        private readonly ISecurityService _securityService;
        private readonly ISignInService _signInService;
        public ConnectController(ISecurityService securityService
          , ISignInService signInService)
        {
            _securityService = securityService;
            _signInService = signInService;
        }

        [HttpPost]
        [Route("authenticate")]
        [AllowAnonymous]
        public async Task<IHttpActionResult> Authenticate(Authenticate authenticate)
        {
            if (authenticate == null) return BadRequest();
            DTO.EpmUser user = await _securityService.GetUserAsync(authenticate.Username, authenticate.Password);
            if (user == null) return BadRequest("Incorrect service number or password.");
            if (!user.IsActive) return BadRequest("This account has not been activated. Please activate account first");
            string hashedPassword = _securityService.GenerateSHA512String(user.Password);
            bool passwordExpired = _securityService.HasPasswordExpired(authenticate.Username, hashedPassword);
            if (passwordExpired) return BadRequest("The password has expired and needs to be changed.");
            Guid id = Helpers.Converter.FromBase64(authenticate.SignInId);
            await _signInService.CompleteSignInAsync(id, authenticate.Username);
            return Ok();
        }

        [HttpPost]
        [Route("winauthenticate")]
        [AllowAnonymous]
        public async Task<IHttpActionResult> WindowsAuthenticate(Authenticate authenticate)
        {
            if (authenticate == null) return BadRequest();
            if (authenticate == null) return BadRequest();
            if (string.IsNullOrWhiteSpace(authenticate.Username)) return BadRequest($"Username is required.");
            if (string.IsNullOrWhiteSpace(authenticate.SignInId)) return BadRequest($"Sign in Id is required.");
            string username = StringCypher.Decrypt(authenticate.Username);
            DTO.EpmUser user = await Task.Run(() => _securityService.GetUserByActiveDirectoryUsername(username));
            if (user == null) return BadRequest("Account not found.");
            if (string.IsNullOrWhiteSpace(user.Email)) return BadRequest("User does not have an email.");
            if (!user.IsActive) return BadRequest("This account has not been activated. Please activate account first.");
            if (string.IsNullOrEmpty(user.Email)) return BadRequest("Missing email address.");
            Guid id = Helpers.Converter.FromBase64(authenticate.SignInId);
            await _signInService.CompleteSignInAsync(id, user.ServiceNumber);
            return Ok();
        }

        [HttpGet]
        [Route("user")]
        [Authorize]
        public async Task<IHttpActionResult> GetUser()
        {
            string serviceNumber = User.Identity.Name;
            DTO.EpmUser user = await Task.Run(() => _securityService.GetUserByServiceNumber(serviceNumber));
            return Ok(user);
        }
    }
}
