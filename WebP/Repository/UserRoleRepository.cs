using Microsoft.EntityFrameworkCore;
using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public class UserRoleRepository : RepositoryBase<LibraryContext, UserRole>
    {
        public UserRoleRepository(IDbContextFactory<LibraryContext> context) : base(context)
        {
        }

        internal async Task<UserRole> FindByUserIdAsync(int userid)
        {
            return await Context.UserRoles.Where(item => item.User.Id == userid).Include(x => x.Role).FirstOrDefaultAsync()
                 ?? throw new Exception($"UserRole not found for the user: {userid}");
        }

        public override Task<UserRole> SaveOrUpdateAsync(UserRole entity)
        {
            Context.Entry(entity.Role).State = EntityState.Unchanged;
            Context.Entry(entity.User).State = EntityState.Unchanged;
            return base.SaveOrUpdateAsync(entity);
        }
    }
}
