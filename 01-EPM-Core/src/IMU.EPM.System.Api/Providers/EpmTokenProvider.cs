using IMU.EPM.System.Service.Contracts;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.DataHandler.Encoder;
using SimpleInjector.Lifestyles;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Web;

namespace IMU.EPM.System.Api.Providers
{
  public class EpmTokenProvider : ISecureDataFormat<AuthenticationTicket>
  {
    private const string AudiencePropertyKey = "client_id";

    private readonly string _issuer = string.Empty;
    public EpmTokenProvider(string issuer)
    {
      _issuer = issuer;
    }
    public string Protect(AuthenticationTicket data)
    {
      if (data == null)
      {
        throw new ArgumentNullException("data");
      }

      string clientId = data.Properties.Dictionary.ContainsKey(AudiencePropertyKey) ? data.Properties.Dictionary[AudiencePropertyKey] : null;

      if (string.IsNullOrWhiteSpace(clientId)) throw new InvalidOperationException("AuthenticationTicket.Properties does not include client");

      using (AsyncScopedLifestyle.BeginScope(Bootstraper.Container))
      {
        IClientService clientBusiness = Bootstraper.Container.GetInstance<IClientService>();
        DTO.Client client = clientBusiness.FindClient(clientId);
        var keyByteArray = TextEncodings.Base64Url.Decode(client.ClientSecret);
        var signingKey = new SymmetricSecurityKey(keyByteArray);
        var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256Signature);
        var issued = data.Properties.IssuedUtc;
        var expires = data.Properties.ExpiresUtc;
        var header = new JwtHeader(signingCredentials);
        var payload = new JwtPayload(_issuer, clientId, data.Identity.Claims, issued.Value.UtcDateTime, expires.Value.UtcDateTime);
        var token = new JwtSecurityToken(header, payload);
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.WriteToken(token);
        return jwt;
      }
    }

    public AuthenticationTicket Unprotect(string protectedText)
    {
      throw new NotImplementedException();
    }
  }
}