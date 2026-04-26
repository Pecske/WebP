using Microsoft.EntityFrameworkCore;
using System.Security.Principal;
using System.Threading.Tasks;
using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public abstract class RepositoryBase<TContext, TEntity> : IRepository<TEntity>
        where TContext : ContextBase
        where TEntity : EntityBase
    {
        protected TContext Context { get; set; }

        public RepositoryBase(TContext context)
        {
            Context = context;
        }

        public async Task<TEntity> SaveOrUpdateAsync(TEntity entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }
            var found = await Context.Set<TEntity>().Where(item => item.Id == entity.Id).FirstOrDefaultAsync();
            if (found != null)
            {
                Context.Set<TEntity>().Update(entity);
            }
            else
            {
                Context.Set<TEntity>().Add(entity);
            }
            await Context.SaveChangesAsync();
            return entity;
        }

        public async Task<TEntity> DeleteByIdAsync(int id)
        {
            var found = await FindByIdAsync(id);
            Context.Set<TEntity>().Remove(found);
            await Context.SaveChangesAsync();
            return found;

        }
        public async Task<List<TEntity>> FindPagedAsync(int? start, int? amount)
        {
            if (start.HasValue && start.Value > 0 && amount.HasValue && amount.Value > 0)
            {
                return await Context.Set<TEntity>().Skip(start.Value - 1).Take(amount.Value).ToListAsync();
            }
            else
            {
                return await FindAllAsync();
            }
        }
        public async Task<TEntity> FindByIdAsync(int id)
        {
            return await Context.Set<TEntity>().Where(item => item.Id == id).FirstOrDefaultAsync()
                ?? throw new Exception($"Entity with id: {id} not found.");
        }
        public async Task<List<TEntity>> FindAllAsync()
        {
            return await Context.Set<TEntity>().ToListAsync();
        }

        public async Task<List<TEntity>> SaveOrUpdateBatchAsync(List<TEntity> entities)
        {
            if (entities == null || entities.Count == 0)
            {
                throw new ArgumentNullException(nameof(entities));
            }
            foreach (var entity in entities)
            {
                var found = await Context.Set<TEntity>().Where(item => item.Id == entity.Id).FirstOrDefaultAsync();
                if (found != null)
                {
                    Context.Set<TEntity>().Update(entity);
                }
                else
                {
                    Context.Set<TEntity>().Add(entity);
                }
            }
            await Context.SaveChangesAsync();
            return entities;
        }
    }
}
