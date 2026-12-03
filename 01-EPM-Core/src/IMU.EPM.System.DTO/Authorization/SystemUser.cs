using System.Collections.Generic;

namespace IMU.EPM.System.DTO
{
  public class SystemUser
  {
    public string Id { get; set; }
    public string FirstName { get; set; }
    public string Surname { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public bool IsActive { get; set; }
    public List<SystemRole> Roles { get; set; }
  }
  public class SystemUserView
  {
    public List<SystemUser> Users { get; set; }
    public int FilteredUsers { get; set; }
    public int TotalUsers { get; set; }
  }
}
