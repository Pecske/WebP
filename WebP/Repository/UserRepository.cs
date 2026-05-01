using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public class UserRepository : RepositoryBase<LibraryContext, User>
    {
        public UserRepository(IDbContextFactory<LibraryContext> context) : base(context)
        {
        }

        public async Task<User> FindByEmailAsync(string email)
        {
            return await Context.Users.Where(item => item.Email == email).FirstOrDefaultAsync() 
                ?? throw new Exception($"Entity with email: {email} not found."); ;
        }
    }
}
