using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class RedirectUriService: Contracts.IRedirectUriService
  {
    private readonly IEpmRepositoryAsync<BE.RedirectUri> _redirectUriRepository;

    public RedirectUriService(IEpmRepositoryAsync<BE.RedirectUri> redirectUriRepository)
    {
      _redirectUriRepository = redirectUriRepository;
    }
    public IEnumerable<DTO.RedirectUri> RetrieveAllRedirectUrisForClient(string clientId)
    {
      return _redirectUriRepository.Queryable().Where(r => r.ClientId == clientId)
        .Select(r => new DTO.RedirectUri
        {
          RedirectUriId = r.RedirectUriId,
          ClientId = r.ClientId,
          Uri = r.Uri
        });
    }

    public DTO.RedirectUri RetrieveRedirectUriForClient(string clientId, string redirectUri)
    {
      IEnumerable<BE.RedirectUri> redirects = _redirectUriRepository.Queryable().Where(r => r.ClientId == clientId).ToList();
      BE.RedirectUri uri = redirects.FirstOrDefault(r => redirectUri.StartsWith(r.Uri));
      return uri == null
        ? null
        : new DTO.RedirectUri
        {
          RedirectUriId = uri.RedirectUriId,
          ClientId = uri.ClientId,
          Uri = uri.Uri
        };
    }

    public DTO.RedirectUri RetrieveRedirectUri(int redirectUriId)
    {
      BE.RedirectUri uri = _redirectUriRepository.Queryable().FirstOrDefault(r => r.RedirectUriId == redirectUriId);

      return uri == null
        ? null
        : new DTO.RedirectUri
        {
          RedirectUriId = uri.RedirectUriId,
          ClientId = uri.ClientId,
          Uri = uri.Uri
        };
    }
  }
}
