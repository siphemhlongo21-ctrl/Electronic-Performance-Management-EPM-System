using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
  public interface IClientService
  {
    DTO.Client ValidateClient(string clientId, string clientSecret);
    DTO.Client FindClient(string clientId);
    IEnumerable<DTO.Client> RetrieveAllActiveClients();
  }
}
