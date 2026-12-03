using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Web.Http;
using IMU.EPM.System.Api.Models;
using System.Net.Http.Headers;
using NLog;
using Newtonsoft;
namespace IMU.EPM.System.Api.Handlers
{
  public class ResponseHandler : DelegatingHandler
  {
    
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
      var response = await base.SendAsync(request, cancellationToken);
      
      try
      {
        response.Headers.Add("cache-control", "no-cache");
        return response;
      }
      catch (Exception ex)
      {        
        return request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
      }

    }    
  }
}