using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class EpmPrincipal : WindowsPrincipal
  {
    public EpmPrincipal(WindowsIdentity identity): base(identity)
    {

    }

    
  }
}
