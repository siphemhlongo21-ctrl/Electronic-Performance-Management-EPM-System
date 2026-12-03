using IMU.EPM.System.Api.Models.Authorization;
using IMU.EPM.System.Service.Contracts;
using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using SimpleInjector.Lifestyles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace IMU.EPM.System.Api.Middlewares
{
  using AppFunc = Func<IDictionary<string, object>, Task>;
  public class ActiveUserMiddleware
  {
    private readonly AppFunc _next;
    public ActiveUserMiddleware(AppFunc next)
    {
      _next = next;
    }

    public async Task Invoke(IDictionary<string, object> environment)
    {
      var context = new OwinContext(environment);
      string userName = context.Authentication.User != null && context.Authentication.User.Identity != null
        ? context.Authentication.User.Identity.Name
        : null;
      if (!string.IsNullOrWhiteSpace(userName))
      {
        using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
        {
          ISecurityService securityService = Bootstraper.Container.GetInstance<ISecurityService>();
          DTO.EpmUser user = securityService.GetUserByServiceNumber(userName);
          if (user == null)
          {
            await _next(environment);
          }
          else
          {
            if (!user.IsActive)
            {
              context.Response.StatusCode = 401;
              context.Response.ReasonPhrase = "This account has not been activated.";
            }
            else
            {
              await _next(environment);
            }
          }
        }
      }
      else
      {
        await _next(environment);
      }
    }
  }
}