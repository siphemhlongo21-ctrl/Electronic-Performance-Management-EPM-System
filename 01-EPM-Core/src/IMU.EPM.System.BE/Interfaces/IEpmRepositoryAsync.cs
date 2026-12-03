using Repository.Pattern.Infrastructure;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE.Interfaces
{
  public interface IEpmRepositoryAsync<TEntity> : IRepository<TEntity> where TEntity : class, IObjectState
  {




  }
}
