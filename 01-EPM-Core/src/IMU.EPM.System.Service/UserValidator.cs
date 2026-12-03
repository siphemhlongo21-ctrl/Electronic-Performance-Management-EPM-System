using IMU.EPM.System.Data;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;

namespace IMU.EPM.System.Service
{
  public class UserValidator: IIdentityValidator<EpmUser>
  {
    private readonly UserManager<EpmUser> _userManager;

    public UserValidator(UserManager<EpmUser> userManager)
    {
      _userManager = userManager;
    }
    public Task<IdentityResult> ValidateAsync(EpmUser item)
    {
      var errors = new List<string>();

      if (item == null)
      {
        errors.Add("User cannot be null");
        return Task.FromResult<IdentityResult>(IdentityResult.Failed(errors.ToArray()));
      }

      if (String.IsNullOrWhiteSpace(item.Email))
      {
        errors.Add("Email address should not be empty");
        return Task.FromResult<IdentityResult>(IdentityResult.Failed(errors.ToArray()));
      }

      if(!EmailValidator.Validate(item.Email)) errors.Add("Email is invalid");

      EpmUser epmUser = _userManager.FindByEmail(item.Email);

      if (epmUser != null) errors.Add("Email already registered");

      if (errors.Any()) return Task.FromResult<IdentityResult>(IdentityResult.Failed(errors.ToArray()));

      return Task.FromResult<IdentityResult>(IdentityResult.Success);
    }
  }

  public class EmailValidator
  {
    public static bool Validate(string email)
    {
      bool isValid = true;

      try
      {
        var mailAddress = new MailAddress(email);
      }
      catch (Exception)
      {
        isValid = false;
      }

      return isValid;
    }
  }
}
