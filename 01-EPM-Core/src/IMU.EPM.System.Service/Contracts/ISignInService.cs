using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
  public interface ISignInService
  {
    DTO.SignIn FindSignIn(Guid signInId);
    Task<Guid> PartiallySignInAsync(string clientId, string redirectUri);
    Task CompleteSignInAsync(Guid signInId, string username);
    Task RemoveSignIn(Guid signInId);
  }
}
