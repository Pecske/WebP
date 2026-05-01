using Microsoft.EntityFrameworkCore;
using WebP.Db;
using WebP.Domains;

namespace WebP.Repository
{
    public class BookBorrowRepository : RepositoryBase<LibraryContext, BookBorrow>
    {
        public BookBorrowRepository(IDbContextFactory<LibraryContext> context) : base(context)
        {
        }

        public async Task<List<BookBorrow>> GetByUserIdAsync(int userId)
        {
            return await Context.BookBorrows
                .Where(item => item.User.Id == userId)
                .ToListAsync();
        }

        public async Task<List<BookBorrow>> GetByBookIdAsync(int bookId)
        {
            return await Context.BookBorrows
                .Where(item => item.Book.Id == bookId)
                .ToListAsync();
        }

        public async Task<BookBorrow> GetByUserAndBookAsync(int userId, int bookId)
        {
            return await Context.BookBorrows
                .FirstOrDefaultAsync(item => item.User.Id == userId && item.Book.Id == bookId)
                ?? throw new InvalidOperationException("There is no record for this user and book combination.");
        }

        public async Task<BookBorrow> DeleteByUserAndBookAsync(int userId, int bookId)
        {
            var found = await GetByUserAndBookAsync(userId, bookId);
            Context.BookBorrows.Remove(found);
            await Context.SaveChangesAsync();
            return found;
        }
    }
}
