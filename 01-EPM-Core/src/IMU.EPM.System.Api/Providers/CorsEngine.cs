using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Cors;

namespace IMU.EPM.System.Api.Providers
{
  public class CorsEngine : ICorsEngine
  {
    public CorsResult EvaluatePolicy(CorsRequestContext requestContext, CorsPolicy policy)
    {
      var result = new CorsResult();
      if (policy.Origins.Any(o => o == requestContext.Origin)) { result.AllowedOrigin = requestContext.Origin; }

      foreach (string header in requestContext.AccessControlRequestHeaders)
      {
        result.AllowedHeaders.Add(header);
      }

      if (policy.Methods.Any(m => string.Compare(m, requestContext.AccessControlRequestMethod, StringComparison.InvariantCultureIgnoreCase) == 0))
      {
        result.AllowedMethods.Add(requestContext.AccessControlRequestMethod);
      }

      return result;
    }
  }
}