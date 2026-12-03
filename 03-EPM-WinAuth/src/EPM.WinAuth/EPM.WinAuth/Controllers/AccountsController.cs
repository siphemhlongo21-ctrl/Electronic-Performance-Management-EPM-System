using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EPM.WinAuth.Controllers
{
  [RoutePrefix("api/accounts")]
  public class AccountsController : ApiController
  {
    private readonly string[] _domains;
    public AccountsController()
    {
      _domains = System.Configuration.ConfigurationManager.AppSettings["domains"].Split(',');
    }

    [Route("authorize/{signInId}")]
    [HttpGet]
    public async Task<IHttpActionResult> GetAuthenticatedUser(string signInId)
    {
      if (string.IsNullOrWhiteSpace(signInId)) return NotFound();
      string username = await Task.Run(() => User != null ? User.Identity.Name : string.Empty);
      if (string.IsNullOrWhiteSpace(username)) return NotFound();
      string[] identifiers = username.Split('\\');
      string domain = identifiers[0];
      if (!_domains.Any(d => d.Equals(domain, StringComparison.OrdinalIgnoreCase))) return NotFound();
      username = StringCypher.Encrypt(identifiers[1]);
      return Ok(username);
    }
  }
}
