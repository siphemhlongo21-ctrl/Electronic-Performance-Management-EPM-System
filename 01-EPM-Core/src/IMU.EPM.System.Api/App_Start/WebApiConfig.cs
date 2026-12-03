using IMU.EPM.System.Api.Filters;
using IMU.EPM.System.Api.Handlers;
using IMU.EPM.System.Service.Contracts;
using Newtonsoft.Json.Serialization;
using SimpleInjector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Http.ExceptionHandling;

namespace IMU.EPM.System.Api
{
  public static class WebApiConfig
  {
    private static IAuthentication _authentication { get; set; }
    public static Container container { get; set; }

    //static WebApiConfig()
    //{
    //  if (container == null) throw new Exception("Container should not be null.");

     
    //}
   
    public static void Register(HttpConfiguration config)
    {
      config.MapHttpAttributeRoutes();
      //config.MessageHandlers.Add(new ResponseHandler());
      // Web API configuration and services     

      // Web API routes
      

      config.Routes.MapHttpRoute(
          name: "DefaultApi",
          routeTemplate: "api/{controller}/{id}",
          defaults: new { id = RouteParameter.Optional }
      );
      config.MessageHandlers.Add(new ResponseHandler());
      config.Services.Replace(typeof(IExceptionHandler), new EpmExceptionHandler());

      config.Formatters.JsonFormatter.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
      config.Formatters.JsonFormatter.UseDataContractJsonSerializer = false;
    }
  }
}
