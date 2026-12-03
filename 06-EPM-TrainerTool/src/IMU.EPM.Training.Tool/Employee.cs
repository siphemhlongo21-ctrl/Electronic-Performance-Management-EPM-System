using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace IMU.EPM.Training.Tool
{
  public class Employee
  {
    
    public string UserId { get; set; }
    [Key]
    public string ServiceNumber { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string Surname { get; set; }
    public string DisplayName { get; set; }
    public bool? IsManager { get; set; }
    public string IsActive { get; set; }
    public string ManagerServiceNumber { get; set; }
    public string Department { get; set; }
    public string Designation { get; set; }
    public string TaskGrade { get; set; }
    public string Email { get; set; }
    public DateTime? DateEngaged { get; set; }
  }
}