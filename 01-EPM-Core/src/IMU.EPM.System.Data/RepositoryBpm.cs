using IMU.EPM.System.BE.Interfaces;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data
{
  public class RepositoryBpm<TEntity>: Repository.Pattern.Ef6.Repository<TEntity>
    , IBpmRepositoryAsync<TEntity> where TEntity: class, IObjectState
  {
    public RepositoryBpm(IDataContextBpmAsync dataContext, IUnitOfWorkBpmAsync unitOfWork)
      : base(dataContext, unitOfWork)
    {

    }
  }
}
