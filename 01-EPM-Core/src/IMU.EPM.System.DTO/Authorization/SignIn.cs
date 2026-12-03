using System;
namespace IMU.EPM.System.DTO
{
  public class SignIn
  {
    public Guid SignInId { get; set; }
    public string ClientId { get; set; }
    public string RedirectUri { get; set; }
    public string Username { get; set; }
  }
}
