using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class PasswordValidator: IIdentityValidator<string>
  {
    public Task<IdentityResult> ValidateAsync(string item)
    {
      var errors = new List<string>();

      if (String.IsNullOrWhiteSpace(item))
      {
        errors.Add("Password cannot be empty.");
        return Task.FromResult<IdentityResult>(IdentityResult.Failed(errors.ToArray()));
      }

      if (item.Length < 6) errors.Add("Password must have 6 charecters or more.");

      if (!item.Any(char.IsDigit)) errors.Add("Password must have atleast one digit");

      if (!item.Any(char.IsUpper)) errors.Add("Password must have atleast one UPPER case charecter");

      if (errors.Any()) return Task.FromResult<IdentityResult>(IdentityResult.Failed(errors.ToArray()));

      return Task.FromResult<IdentityResult>(IdentityResult.Success);
    }

  }
}
