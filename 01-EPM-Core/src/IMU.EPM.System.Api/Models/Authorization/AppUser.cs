using Microsoft.AspNet.Identity.EntityFramework;
using System.ComponentModel.DataAnnotations;

namespace IMU.EPM.System.Api.Models.Authorization
{
  public class AppUser : IdentityUser
  {
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string Surname { get; set; }
    [Required]
    public bool IsActive { get; set; }
  }
}