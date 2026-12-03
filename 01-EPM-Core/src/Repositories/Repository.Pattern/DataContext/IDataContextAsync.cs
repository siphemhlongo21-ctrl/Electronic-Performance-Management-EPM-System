using System.Threading;
using System.Threading.Tasks;
using System.Data.Entity;

namespace Repository.Pattern.DataContext
{
  public interface IDataContextAsync : IDataContext
  {
    DbContext Context { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    Task<int> SaveChangesAsync();
  }
}