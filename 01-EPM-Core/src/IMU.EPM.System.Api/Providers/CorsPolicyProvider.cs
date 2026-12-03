using IMU.EPM.System.Service.Contracts;
using Microsoft.Owin;
using Microsoft.Owin.Cors;
using SimpleInjector.Lifestyles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Cors;

namespace IMU.EPM.System.Api.Providers
{
  public class CorsPolicyProvider : ICorsPolicyProvider
  {
    public Task<CorsPolicy> GetCorsPolicyAsync(IOwinRequest request)
    {
      using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
      {
        var client = Bootstraper.Container.GetInstance<IClientService>();
        List<string> allowedOrigins = client.RetrieveAllActiveClients().Select(c => c.AllowedOrigin).ToList();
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
        //policy.AllowAnyHeader = true;
        policy.Headers.Add("Content-Type");
        return Task.FromResult(policy);
      }
    }
  }
}