using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public class BookRepository : RepositoryBase<LibraryContext, Book>
    {
        public BookRepository(LibraryContext context) : base(context)
        {
        }
    }
}
