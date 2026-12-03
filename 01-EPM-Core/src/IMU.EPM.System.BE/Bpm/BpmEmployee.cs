using Repository.Pattern.Ef6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace IMU.EPM.System.BE.Bpm
{
  public class BpmEmployee : Entity
  {
    
    public string UserId { get; set; }
    [Key]
    public string ServiceNumber { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string Surname { get; set; }
    [NotMapped]
    public string DisplayName { get; set; }
    //[NotMapped]
    public bool IsManager { get; set; }
    public string ManagerServiceNumber { get; set; }
    public string IsActive { get; set; }
    public string ReportsToPostId { get; set; }
  }
}
