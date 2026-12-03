using IMU.EPM.System.Data;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class ApplicationUserManager : UserManager<EpmUser>
  {
    public ApplicationUserManager(IUserStore<EpmUser> store)
            : base(store)
    {
    }
  }
}
