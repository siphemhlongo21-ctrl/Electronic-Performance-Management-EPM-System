using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

namespace IMU.Locomotion.Api.Models.Authorization
{
  public class PasswordHasher : IPasswordHasher
  {
    public string HashPassword(string password)
    {
      if (string.IsNullOrWhiteSpace(password)) throw new ArgumentNullException(nameof(password));
      var provider = new SHA512CryptoServiceProvider();
      byte[] byteValue = System.Text.Encoding.UTF8.GetBytes(password);
      byte[] byteHash = provider.ComputeHash(byteValue);
      return Convert.ToBase64String(byteHash);
    }

    public PasswordVerificationResult VerifyHashedPassword(string hashedPassword, string providedPassword)
    {
      if (string.IsNullOrWhiteSpace(hashedPassword)) throw new ArgumentNullException(nameof(hashedPassword));
      if (string.IsNullOrWhiteSpace(providedPassword)) throw new ArgumentNullException(nameof(providedPassword));
      string hashedProvidedPassword = HashPassword(providedPassword);
      bool isSamePassword = string.Compare(hashedPassword, hashedProvidedPassword) == 0;
      return isSamePassword ? PasswordVerificationResult.Success
        : PasswordVerificationResult.Failed;
    }
  }
}