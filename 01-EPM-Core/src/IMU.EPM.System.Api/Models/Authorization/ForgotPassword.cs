using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.Locomotion.Api.Models.Authorization
{
  public class ForgotPassword
  {
    public string ServiceNumber { get; set; }
    public string Token { get; set; }
    public string Password { get; set; }
  }

  public class ForgotPasswordRequest
  {
    public string ServiceNumber { get; set; }
    public string Email { get; set; }
  }
}