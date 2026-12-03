using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data.UnitOfWork
{
  public class UnitOfWorkBpm: Repository.Pattern.Ef6.UnitOfWork, IUnitOfWorkBpmAsync
  {
    public UnitOfWorkBpm(IDataContextBpmAsync dataContext) : base(dataContext)
    {

    }
  }
}
