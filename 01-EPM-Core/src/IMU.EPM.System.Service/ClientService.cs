using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class ClientService: Contracts.IClientService
  {
    private readonly IEpmRepositoryAsync<BE.Client> _clientReposistory;
    public ClientService(IEpmRepositoryAsync<BE.Client> clientReposistory)
    {
      _clientReposistory = clientReposistory;
    }
    public DTO.Client ValidateClient(string clientId, string clientSecret)
    {
      BE.Client client = _clientReposistory
        .Queryable()
        .FirstOrDefault(c => c.ClientId == clientId && c.ClientSecret == clientSecret && c.Active); 
      if (client == null) return null;

      return new DTO.Client
      {
        ClientId = client.ClientId,
        ClientSecret = client.ClientSecret,
        ClientName = client.ClientName,
        Active = client.Active,
        AllowedOrigin = client.AllowedOrigin,
        RefreshTokenLifetime = client.RefreshTokenLifetime
      };

    }

    
    public DTO.Client FindClient(string clientId)
    {
      BE.Client client = _clientReposistory.Queryable().FirstOrDefault(c => c.ClientId == clientId && c.Active);
      return client == null
        ? null
        : new DTO.Client
        {
          ClientId = client.ClientId,
          ClientSecret = client.ClientSecret,
          ClientName = client.ClientName,
          Active = client.Active,
          AllowedOrigin = client.AllowedOrigin,
          RefreshTokenLifetime = client.RefreshTokenLifetime
        };
    }

    public IEnumerable<DTO.Client> RetrieveAllActiveClients()
    {
      return _clientReposistory.Queryable()
        .Where(c => c.Active)
        .Select(c => new DTO.Client
        {
          ClientId = c.ClientId,
          ClientSecret = c.ClientSecret,
          ClientName = c.ClientName,
          Active = c.Active,
          AllowedOrigin = c.AllowedOrigin,
          RefreshTokenLifetime = c.RefreshTokenLifetime
        }).AsEnumerable();
    }
  }
}
