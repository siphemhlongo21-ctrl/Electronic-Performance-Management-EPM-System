using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace IMU.EPM.System.Api.Controllers
{
  public class BadRequestWithErrors: IHttpActionResult
  {
    public BadRequestWithErrors(List<string> errors, HttpRequestMessage message)
    {
      Errors = errors ?? throw new ArgumentNullException(nameof(errors));
      Message = message ?? throw new ArgumentNullException(nameof(message));
    }

    public HttpRequestMessage Message { get; private set; }
    public List<string> Errors { get; private set; }

    public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
    {
      return Task.FromResult(Execute());
    }

    public HttpResponseMessage Execute()
    {
      var response = new HttpResponseMessage(global::System.Net.HttpStatusCode.BadRequest)
      {
        Content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(Errors)),
        RequestMessage = Message
      };
      return response;
    }
  }
}