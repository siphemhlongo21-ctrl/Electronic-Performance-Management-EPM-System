using System;
namespace IMU.EPM.System.DTO
{
  public class RefreshToken
  {
    public string Id { get; set; }
    public string ClientId { get; set; }
    public string Username { get; set; }
    public DateTime? ExpiryTime { get; set; }
    public DateTime? IssuedTime { get; set; }
    public string ProtectedTicket { get; set; }
  }
}
