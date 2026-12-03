using IMU.EPM.System.Api.Models.Authorization;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Service.Contracts;
using Helpers = IMU.EPM.System.Api.Helpers;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using SimpleInjector.Lifestyles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace IMU.EPM.System.Api.Providers
{
  public class OAuth2AuthorizationServerProvider : OAuthAuthorizationServerProvider
  {
    public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
    {
      string allowedOrigin = context.OwinContext.Get<string>("ta:clientAllowedOrigin");
      if (allowedOrigin == null) allowedOrigin = "*";
      context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { allowedOrigin });

      using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
      {
        var passwordHasher = Bootstraper.Container.GetInstance<IPasswordHasher>();
        var securityService = Bootstraper.Container.GetInstance<ISecurityService>();
        EpmUser user = await securityService.GetUserAsync(context.UserName, context.Password);
        if (user == null || !user.IsActive)
        {
          context.SetError("invalid_grant", "Invalid grant");
          return;
        }
        var identity = new ClaimsIdentity(context.Options.AuthenticationType);
        identity.AddClaim(new Claim(ClaimTypes.Name, user.ServiceNumber));
        identity.AddClaim(new Claim(ClaimTypes.GivenName, user.FirstName));
        identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));
        identity.AddClaim(new Claim(ClaimTypes.Surname, user.Surname));
        foreach (var role in user.Claims.Split(','))
        {
          identity.AddClaim(new Claim(ClaimTypes.Role, role));
        }
        if (user.IsManager) identity.AddClaim(new Claim(ClaimTypes.Role, Helpers.Constants.ManagerRole));
        if (user.IsDelegated) identity.AddClaim(new Claim(ClaimTypes.Role, Helpers.Constants.DelegateRole));
        var props = new AuthenticationProperties(
          new Dictionary<string, string>
      {
        { "client_id", (context.ClientId == null)? string.Empty : context.ClientId },
        { "userName", context.UserName }
      });

        var ticket = new AuthenticationTicket(identity, props);
        await Task.FromResult(context.Validated(ticket));
      }
    }

    public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
    {
      if (!context.TryGetFormCredentials(out string clientId, out string clientSecret))
      {
        context.SetError("invalid_client", "Invalid client");
        return;
      }

      using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
      {
        var clientBo = Bootstraper.Container.GetInstance<IClientService>();
        DTO.Client client = clientBo.ValidateClient(clientId, clientSecret);
        if (client == null || !client.Active)
        {
          context.SetError("invalid_client", "Invalid client");
          return;
        }
        context.OwinContext.Set<Client>("ta:client", client);
        context.OwinContext.Set<string>("ta:clientAllowedOrigin", client.AllowedOrigin);
        context.OwinContext.Set<string>("ta:clientRefreshTokenLifetime", client.RefreshTokenLifetime.ToString());
      }

      await Task.FromResult(context.Validated(clientId));
    }

    public override Task GrantRefreshToken(OAuthGrantRefreshTokenContext context)
    {
      var originalClient = context.Ticket.Properties.Dictionary["client_id"];
      var currentClient = context.ClientId;
      if (string.Compare(originalClient, currentClient) != 0)
      {
        context.SetError("invalid_client");
        return Task.FromResult<object>(null);
      }

      var identity = new ClaimsIdentity(context.Ticket.Identity);
      var ticket = new AuthenticationTicket(identity, context.Ticket.Properties);
      context.Validated(ticket);
      return Task.FromResult<object>(null);
    }

    public override Task TokenEndpoint(OAuthTokenEndpointContext context)
    {
      foreach (KeyValuePair<string, string> property in context.Properties.Dictionary)
      {
        context.AdditionalResponseParameters.Add(property.Key, property.Value);
      }
      return Task.FromResult<object>(null);
    }

    public override async Task AuthorizeEndpoint(OAuthAuthorizeEndpointContext context)
    {
      string allowedOrigin = context.OwinContext.Get<string>("ta:clientAllowedOrigin");
      if (allowedOrigin == null) allowedOrigin = "*";
      context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { allowedOrigin });

      if (string.Compare(context.Request.Method, "options", StringComparison.OrdinalIgnoreCase) == 0)
      {
        if (context.Request.Headers.TryGetValue("Access-Control-Allow-Headers", out string[] headers))
        {
          context.Response.Headers.Add("Access-Control-Allow-Headers", headers);
        }
        context.RequestCompleted();
        return;
      }
      string signInId = context.OwinContext.Get<string>("ta:signInId");
      if (string.IsNullOrWhiteSpace(signInId))
      {
        using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
        {
          var redirectUri = context.OwinContext.Get<DTO.RedirectUri>("ta:redirectUri");
          var signInBusiness = Bootstraper.Container.GetInstance<ISignInService>();
          Guid id = await signInBusiness.PartiallySignInAsync(context.AuthorizeRequest.ClientId, context.AuthorizeRequest.RedirectUri);
          string convertedId = Helpers.Converter.ToBase64(id);
          string url = string.Format(Helpers.ConfigurationHelper.GetAppSetting("IdentityProviderUrl"), convertedId);
          context.Response.Redirect(url);
          context.RequestCompleted();
        }
      }
      else
      {
        using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
        {
          var redirectUri = context.OwinContext.Get<DTO.RedirectUri>("ta:redirectUri");
          var signInBusiness = Bootstraper.Container.GetInstance<ISignInService>();
          DTO.SignIn signIn = signInBusiness.FindSignIn(Helpers.Converter.FromBase64(signInId));
          if (signIn == null)
          {
            context.Response.Redirect(HttpUtility.UrlEncode(redirectUri.Uri + "/?error=invalid grant"));
            context.RequestCompleted();
          }
          else
          {
            var identity = new ClaimsIdentity("Bearer");
            ISecurityService securityService = Bootstraper.Container.GetInstance<ISecurityService>();
            DTO.EpmUser user = securityService.GetUserByServiceNumber(signIn.Username);
            identity.AddClaim(new Claim(ClaimTypes.Name, user.ServiceNumber));
            identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));
            identity.AddClaim(new Claim(ClaimTypes.GivenName, user.FirstName));
            identity.AddClaim(new Claim(ClaimTypes.Surname, user.Surname));            
            foreach (string role in user.Claims.Split(','))
            {
              identity.AddClaim(new Claim(ClaimTypes.Role, role));
            }
            if (user.IsManager) identity.AddClaim(new Claim(ClaimTypes.Role, Helpers.Constants.ManagerRole));
            if (user.IsDelegated) identity.AddClaim(new Claim(ClaimTypes.Role, Helpers.Constants.DelegateRole));
            context.OwinContext.Authentication.SignIn(identity);
            context.RequestCompleted();
          }

        }
      }

    }

    public override Task GrantAuthorizationCode(OAuthGrantAuthorizationCodeContext context)
    {


      return base.GrantAuthorizationCode(context);
    }

    public override Task ValidateAuthorizeRequest(OAuthValidateAuthorizeRequestContext context)
    {
      if (string.IsNullOrWhiteSpace(context.AuthorizeRequest.ResponseType)
        || string.Compare(context.AuthorizeRequest.ResponseType, "token") != 0
        || string.IsNullOrWhiteSpace(context.AuthorizeRequest.ClientId))
      {
        context.SetError("invalid_grant");
        return Task.FromResult<object>(null);
      }
      using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
      {
        string clientId = context.AuthorizeRequest.ClientId;
        var client = Bootstraper.Container.GetInstance<IClientService>();
        DTO.Client clientDto = client.FindClient(clientId);
        if (clientDto == null)
        {
          context.SetError("invalid_grant");
          return Task.FromResult<object>(null);
        }

        string signInId = null;
        IList<string> ids = context.Request.Query.GetValues("id");
        if (ids != null)
        {
          signInId = ids.FirstOrDefault();
          context.OwinContext.Set<string>("ta:signInId", signInId);
        }

        context.OwinContext.Set<DTO.Client>("ta:client", clientDto);
        context.OwinContext.Set<string>("ta:clientAllowedOrigin", clientDto.AllowedOrigin);
        context.OwinContext.Set<string>("ta:clientRefreshTokenLifetime", clientDto.RefreshTokenLifetime.ToString());

        context.OwinContext.Set<string>("ta:clientRefreshTokenLifetime", clientDto.RefreshTokenLifetime.ToString());
      }
      context.Validated();
      return Task.FromResult<object>(null);
    }

    public override Task ValidateClientRedirectUri(OAuthValidateClientRedirectUriContext context)
    {
      if (string.IsNullOrWhiteSpace(context.ClientId) || string.IsNullOrWhiteSpace(context.RedirectUri))
      {
        context.SetError("invalid_grant");
        return Task.FromResult<object>(null);
      }

      using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
      {
        var redirectService = Bootstraper.Container.GetInstance<IRedirectUriService>();
        DTO.RedirectUri uri = redirectService.RetrieveRedirectUriForClient(context.ClientId, context.RedirectUri);
        if (uri == null)
        {
          context.SetError("invalid_grant");
          return Task.FromResult<object>(null);
        }
        context.OwinContext.Set<DTO.RedirectUri>("ta:redirectUri", uri);
        context.OwinContext.Set<string>("ta:uri", context.RedirectUri);
      }
      context.Validated();
      return Task.FromResult<object>(null);
    }
  }
}