namespace IMU.EPM.System.DTO
{
  public class Client
  {
    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public string ClientName { get; set; }
    public bool Active { get; set; }
    public string AllowedOrigin { get; set; }
    public int RefreshTokenLifetime { get; set; }
  }
}
