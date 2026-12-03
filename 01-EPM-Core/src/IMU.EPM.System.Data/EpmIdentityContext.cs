using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data
{
  public class EpmIdentityContext: IdentityDbContext<EpmUser>
  {
    public EpmIdentityContext()
      : base("EPMDataContext")
    {

    }

    

    public static EpmIdentityContext Create()
    {
      return new EpmIdentityContext();
    }
  }

  public class EpmUser : IdentityUser
  {
    [Required]
    public string DisplayName { get; set; }
  }
}

