using Microsoft.EntityFrameworkCore;
using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public class RoleRepository : RepositoryBase<LibraryContext, Role>
    {
        public RoleRepository(IDbContextFactory<LibraryContext> context) : base(context)
        {
        }
        public async Task<Role> FindByNameAsync(string name)
        {
            return await Context.Roles.Where(item => item.Name == name).FirstOrDefaultAsync()
                ?? throw new Exception($"Entity with name: {name} not found."); ;
        }
    }
}
