using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace IMU.EPM.Training.Tool
{
  public class EpmUser
  {
    [Key]
    public int UserId { get; set; }
    public string ActiveDirectoryUsername { get; set; }
    public string ServiceNumber { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public bool IsActive { get; set; }

  }
}