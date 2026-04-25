using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public class UserRoleRepository : RepositoryBase<LibraryContext, UserRole>
    {
        public UserRoleRepository(LibraryContext context) : base(context)
        {
        }
    }
}
