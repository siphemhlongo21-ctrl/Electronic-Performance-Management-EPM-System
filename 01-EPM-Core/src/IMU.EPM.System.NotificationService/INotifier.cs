using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IMU.EPM.System.NotificationService
{
  public interface INotifier
  {
    void Begin(CancellationToken token);
    void Process();
  }
}
