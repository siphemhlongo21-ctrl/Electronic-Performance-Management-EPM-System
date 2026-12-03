using EPM.WinAuth.Models;
using Microsoft.Owin;
using Microsoft.Owin.Cors;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Cors;

namespace IMU.EPM.System.Api.Providers
{
  public class CorsPolicyProvider : ICorsPolicyProvider
  {
    public Task<CorsPolicy> GetCorsPolicyAsync(IOwinRequest request)
    {
      var client = new CorsClient();
      List<string> allowedOrigins = client.GetAllAllowedClients().Select(c => c.AllowedOrigin).ToList();
      var policy = new CorsPolicy();
      foreach (string origin in allowedOrigins)
      {
        policy.Origins.Add(origin);
      }      
      var allowedMethods = new List<string> { "GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS" };
      foreach (string method in allowedMethods)
      {
        policy.Methods.Add(method);
      }
      policy.Headers.Add("Content-Type");     
      return Task.FromResult(policy);
    }
  }
}