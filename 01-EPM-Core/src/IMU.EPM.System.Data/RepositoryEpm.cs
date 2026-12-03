using IMU.EPM.System.BE.Interfaces;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data
{
  public class RepositoryEpm<TEntity> : Repository.Pattern.Ef6.Repository<TEntity>, IEpmRepositoryAsync<TEntity> where TEntity : class, IObjectState
  {
    public RepositoryEpm(IDataContextEpmAsync dataContext, IUnitOfWorkEpmAsync unitOfWork)
      :base(dataContext, unitOfWork)
    {

    }
  }
}
