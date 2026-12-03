using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace IMU.EPM.System.Api.Models.Authorization
{
  public static class UserManagerExtensions
  {
    //public static string GetUserId(this UserManager<AppUser, string> userManager, string userName)
    //{
    //  if (string.IsNullOrWhiteSpace(userName)) throw new ArgumentNullException(nameof(userName));
    //  AppUser user = userManager.FindByName(userName);
    //  if (user == null) throw new Exception("User does not exists.");
    //  return user.Id;
    //}

    //public static async Task<string> GetUserIdAsync(this UserManager<AppUser, string> userManager, string userName)
    //{
    //  if (string.IsNullOrWhiteSpace(userName)) throw new ArgumentNullException(nameof(userName));
    //  AppUser user = await userManager.FindByNameAsync(userName);
    //  if (user == null) throw new Exception("User does not exists.");
    //  return user.Id;
    //}

    //public static async Task<AppUser> GetAppUserAsync(this UserManager<AppUser, string> userManager, IPasswordHasher passwordHasher, string username, string password)
    //{
    //  password = passwordHasher.HashPassword(password);
    //  return await userManager.FindAsync(username, password);
    //}
  }
}