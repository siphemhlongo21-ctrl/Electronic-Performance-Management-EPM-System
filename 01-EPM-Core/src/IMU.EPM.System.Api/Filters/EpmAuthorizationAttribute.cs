using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Threading;
using System.Threading.Tasks;
using IMU.EPM.System.Service.Contracts;
using System.Net.Http;
using System.Net;
using IMU.EPM.System.Service;
using IMU.EPM.System.DTO;
using SimpleInjector.Lifestyles;

namespace IMU.EPM.System.Api.Filters
{
  public class EpmAuthorizationAttribute : AuthorizeAttribute
  {
   
    private  ISecurityService _securityService;
    private object _lock = new object();
    public override void OnAuthorization(HttpActionContext actionContext)
    {
      HttpRequestMessage request = actionContext.Request;

      IEnumerable<string> tokens;

      if (!request.Headers.TryGetValues("ServiceToken", out tokens))
      {
        actionContext.Response = request.CreateErrorResponse(HttpStatusCode.Unauthorized, "You are not authorized.");
        return;
      }

      using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
      {
        lock (_lock)
        {
          _securityService = Bootstraper.Container.GetInstance<ISecurityService>();

          var serviceNumber = _securityService.GetDecryptedUsername(tokens.FirstOrDefault());

          EpmUser user = _securityService.GetUserByServiceNumber(serviceNumber);
          if (user == null)
          {
            actionContext.Response = request.CreateErrorResponse(HttpStatusCode.Unauthorized, "You are not authorized.");
            return;
          }

          if (!String.IsNullOrWhiteSpace(Roles))
          {
            string[] claimRoles = Roles.Split(',');

            IEnumerable<string> epmRoles = _securityService.GetUserRoles(serviceNumber);

            if (!epmRoles.Any(r => claimRoles.Contains(r)))
            {
              actionContext.Response = request.CreateErrorResponse(HttpStatusCode.Unauthorized, "You are not authorized.");
              return;
            }
          }
        }        
      }     
    }    
  }
}