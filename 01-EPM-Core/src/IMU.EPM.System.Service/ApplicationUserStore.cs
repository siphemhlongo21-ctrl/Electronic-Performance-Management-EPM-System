using IMU.EPM.System.Data;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class ApplicationUserStore: UserStore<EpmUser>, IUserStore<EpmUser>
  {
    public ApplicationUserStore()
            : this(new EpmIdentityContext())
    {
      base.DisposeContext = true;
    }

    public ApplicationUserStore(DbContext context)
        : base(context)
    {
    }
  }
}
