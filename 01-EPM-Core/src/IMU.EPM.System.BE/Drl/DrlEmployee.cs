using Repository.Pattern.Ef6;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE.Drl
{
  public class DrlEmployee: Entity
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
    public Nullable<DateTime> DateEngaged { get; set; }
  }
}
