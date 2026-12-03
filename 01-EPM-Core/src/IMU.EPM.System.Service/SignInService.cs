using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class SignInService : Contracts.ISignInService
  {
    private readonly IEpmRepositoryAsync<BE.SignIn> _signInRepository;
    private readonly IUnitOfWorkEpmAsync _unitOfWork;

    public SignInService(IEpmRepositoryAsync<BE.SignIn> signInRepository
      , IUnitOfWorkEpmAsync unitOfWork)
    {
      _signInRepository = signInRepository;
      _unitOfWork = unitOfWork;
    }
    public DTO.SignIn FindSignIn(Guid signInId)
    {
      BE.SignIn signIn = _signInRepository.Queryable().FirstOrDefault(s => s.SignInId == signInId);

      return signIn == null
        ? null
        : new DTO.SignIn
        {
          SignInId = signIn.SignInId,
          ClientId = signIn.ClientId,
          RedirectUri = signIn.RedirectUri,
          Username = signIn.Username
        };
    }    

    public async Task<Guid> PartiallySignInAsync(string clientId, string redirectUri)
    {
      if (clientId == null) throw new ArgumentNullException(nameof(clientId));
      var signIn = new BE.SignIn
      {
        SignInId = Guid.NewGuid(),
        ClientId = clientId,
        RedirectUri = redirectUri,
        PartialSignInTime = DateTime.Now
      };
      _signInRepository.Insert(signIn);
      await _unitOfWork.SaveChangesAsync();
      return signIn.SignInId;
    }

    public async Task CompleteSignInAsync(Guid signInId, string username)
    {
      if (string.IsNullOrWhiteSpace(username)) throw new ArgumentNullException(nameof(username));
      BE.SignIn signIn = _signInRepository.Queryable().FirstOrDefault(s => s.SignInId == signInId);
      if (signIn == null || !string.IsNullOrWhiteSpace(signIn.Username)) throw new BusinessRuleViolation("Invalid sign in.");
      signIn.Username = username;
      _signInRepository.Update(signIn);
      await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveSignIn(Guid signInId)
    {
      _signInRepository.Delete(signInId);
      await _unitOfWork.SaveChangesAsync();
    }
  }
}
