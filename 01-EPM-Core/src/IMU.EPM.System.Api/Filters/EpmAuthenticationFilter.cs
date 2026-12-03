using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Filters;
using System.Web.Http.Controllers;
using IMU.EPM.System.Service.Contracts;
using System.Web.Http;
using System.Security.Principal;
using IMU.EPM.System.DTO;
using SimpleInjector;
namespace IMU.EPM.System.Api.Filters
{

  public class EpmAuthenticationFilter : IAuthentication
  {
    private  ISecurityService _securityService;
 

    public Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
    {
      HttpRequestMessage request = context.Request;      

      IEnumerable<string> tokens;      

      if (!request.Headers.TryGetValues("ServiceToken", out tokens))
      {
        context.ErrorResult = new AuthenticationFailureResult("Not authorized", request);
        return Task.FromResult(0);
      }

      string serviceNumber = _securityService.GetDecryptedUsername(tokens.First());

      EpmUser epmUser = _securityService.GetUserByServiceNumber(serviceNumber);

      if (epmUser == null)
      {
        context.ErrorResult = new AuthenticationFailureResult("User does not exists", request);
        return Task.FromResult(0);
      }   

      return Task.FromResult(0);
    }

    public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
    {
      return Task.FromResult(0);
    }

    public bool AllowMultiple
    {
      get { throw new NotImplementedException(); }
    }

    public ISecurityService SecurityService
    {
      get
      {
        return _securityService;
      }
      set
      {
        if (value != null)
        {
          _securityService = value;
        }
      }
    }
  }



  public class AuthenticationFailureResult : IHttpActionResult
  {
    public AuthenticationFailureResult(string reasonPhrase, HttpRequestMessage request)
    {
      ReasonPhrase = reasonPhrase;
      Request = request;
    }

    public string ReasonPhrase { get; private set; }

    public HttpRequestMessage Request { get; private set; }

    public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
    {
      return Task.FromResult(Execute());
    }

    private HttpResponseMessage Execute()
    {
      HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
      response.RequestMessage = Request;
      response.ReasonPhrase = ReasonPhrase;
      return response;
    }
  }
}