using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
    public class CopyPlanRequest
    {
        public int ReviewId { get; set; }
        public string ManagerServiceNumber { get; set; }
        public string ServiceNumber { get; set; }
        public int ReviewPeriodId { get; set; }
    }
}
