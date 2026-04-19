using System.Security.Principal;
using WebP.Domains;

namespace WebP.Repository
{
    public interface IRepository<T> where T : EntityBase
    {
        Task<T> SaveOrUpdateAsync(T entity);
        Task<T?> DeleteByIdAsync(int id);
        Task<T?> FindByIdAsync(int id);
        Task<List<T>> FindAllAsync();
    }
}
