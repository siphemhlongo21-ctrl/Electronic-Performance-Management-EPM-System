using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
  public interface IRedirectUriService
  {
    IEnumerable<DTO.RedirectUri> RetrieveAllRedirectUrisForClient(string clientId);
    DTO.RedirectUri RetrieveRedirectUriForClient(string clientId, string redirectUri);
    DTO.RedirectUri RetrieveRedirectUri(int redirectUriId);
  }
}
