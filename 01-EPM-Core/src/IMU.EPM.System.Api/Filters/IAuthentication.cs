using IMU.EPM.System.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;

namespace IMU.EPM.System.Api.Filters
{
  public interface IAuthentication: IAuthenticationFilter
  {
    ISecurityService SecurityService { get; set; }
  }
}