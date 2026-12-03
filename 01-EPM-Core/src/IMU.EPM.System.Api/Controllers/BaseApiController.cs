using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace IMU.EPM.System.Api.Controllers
{
    public class BaseApiController : ApiController
    {
    protected BadRequestWithErrors BadRequest(List<string> errors)
    {
      return new BadRequestWithErrors(errors, Request);
    }
  }
}
