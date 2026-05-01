using Microsoft.EntityFrameworkCore;
using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public class BookRepository : RepositoryBase<LibraryContext, Book>
    {
        public BookRepository(IDbContextFactory<LibraryContext> context) : base(context)
        {
        }
    }
}
