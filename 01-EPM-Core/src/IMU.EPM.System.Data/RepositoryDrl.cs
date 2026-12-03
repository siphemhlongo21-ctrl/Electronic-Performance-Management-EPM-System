using IMU.EPM.System.BE.Interfaces;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data
{
  public class RepositoryDrl<TEntity>: Repository.Pattern.Ef6.Repository<TEntity>
    , IDrlRepositoryAsync<TEntity> where TEntity: class, IObjectState
  {
    public RepositoryDrl(IDataContextDrlAsync dataContext, IUnitOfWorkDrlAsync unitOfwork)
      : base(dataContext, unitOfwork)
    {

    }
  }
}
