using IMU.EPM.System.Api.Models.Authorization;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace IMU.Locomotion.Api.Models.Authorization
{
  public static class Security
  {
    //public static Task<IdentityUser> AuthenticateAsync(this UserManager<AppUser, string> userManager, IPasswordHasher passwordHasher, string userName, string password)
    //{
    //  if (string.IsNullOrWhiteSpace(userName)) throw new ArgumentNullException(nameof(userName));
    //  if (string.IsNullOrWhiteSpace(password)) throw new ArgumentNullException(nameof(password));
    //  string hashedUserName = passwordHasher.HashPassword(userName);
    //  string hashedPassword = passwordHasher.HashPassword(password);

    //  IdentityUser user = userManager.Users.FirstOrDefault(u => u.UserName == hashedUserName && u.PasswordHash == hashedPassword);
    //  return Task.FromResult(user);
    //}
  }
}