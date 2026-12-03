using IMU.EPM.System.Api.Helpers;
using IMU.EPM.System.Api.Providers;
using IMU.EPM.System.Service.Contracts;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.DataHandler.Encoder;
using Microsoft.Owin.Security.Jwt;
using Microsoft.Owin.Security.OAuth;
using Owin;
using SimpleInjector.Lifestyles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.EPM.System.Api
{
  public partial class Startup
  {
    private void ConfigureAuth(IAppBuilder app)
    {
      using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
      {
        var oauthProvider = new OAuth2AuthorizationServerProvider();
        IClientService client = Bootstraper.Container.GetInstance<IClientService>();
        IEnumerable<DTO.Client> clients = client.RetrieveAllActiveClients().ToList();
        IEnumerable<string> audiences = clients.Select(c => c.ClientId).ToList();
        var issuer = ConfigurationHelper.GetAppSetting("issuer");
        IEnumerable<IIssuerSecurityKeyProvider> keyProviders = clients.Select(c => new SymmetricKeyIssuerSecurityKeyProvider(issuer, TextEncodings.Base64Url.Decode(c.ClientSecret))).ToList();
        var oauthOptions = new OAuthAuthorizationServerOptions
        {
          Provider = oauthProvider,
          AuthenticationType = "Bearer",
          AccessTokenFormat = new EpmTokenProvider(issuer),
          //RefreshTokenProvider = new RefreshTokenProvider(),
          //AuthorizationCodeProvider = new Providers.AuthorizationCodeProvider(),
          TokenEndpointPath = new PathString("/token"),
          AuthorizeEndpointPath = new PathString("/connect/authorize"),
          AccessTokenExpireTimeSpan = TimeSpan.FromDays(30),
          AllowInsecureHttp = true
        };
        app.UseOAuthAuthorizationServer(oauthOptions);
        app.UseJwtBearerAuthentication(new Microsoft.Owin.Security.Jwt.JwtBearerAuthenticationOptions
        {
          AuthenticationType = "Bearer",
          AuthenticationMode = AuthenticationMode.Active,
          AllowedAudiences = audiences,
          IssuerSecurityKeyProviders = keyProviders
        });
      }
    }
  }

  internal class JwtBearerAuthenticationOptions
  {
    public string AuthenticationType { get; set; }
    public AuthenticationMode AuthenticationMode { get; set; }
    public IEnumerable<string> AllowedAudiences { get; set; }
    public IEnumerable<IIssuerSecurityKeyProvider> IssuerSecurityKeyProviders { get; set; }
  }
}