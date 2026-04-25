using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public class EndpointRoleRepository : RepositoryBase<LibraryContext, EndpointRole>
    {
        public EndpointRoleRepository(LibraryContext context) : base(context)
        {
        }
    }
}
