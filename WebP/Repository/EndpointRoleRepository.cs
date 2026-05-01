using Microsoft.EntityFrameworkCore;
using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public class EndpointRoleRepository : RepositoryBase<LibraryContext, EndpointRole>
    {
        public EndpointRoleRepository(IDbContextFactory<LibraryContext> context) : base(context)
        {
        }
    }
}
