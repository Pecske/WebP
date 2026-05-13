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

        public async Task<BookBorrow> GetByBookIdAsync(int bookId)
        {
            return await Context.BookBorrows
                .Include(item => item.User)
                .Include(item => item.Book)
                .FirstOrDefaultAsync(item => item.Book.Id == bookId)
                ?? throw new InvalidOperationException("There is no record for this book.");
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
        public override Task<BookBorrow> SaveOrUpdateAsync(BookBorrow entity)
        {
            Context.Entry(entity.Book).State = EntityState.Unchanged;
            Context.Entry(entity.User).State = EntityState.Unchanged;
            return base.SaveOrUpdateAsync(entity);
        }

        public override async Task<List<BookBorrow>> SaveOrUpdateBatchAsync(List<BookBorrow> entities)
        {
            if (entities == null || entities.Count == 0)
            {
                throw new ArgumentNullException(nameof(entities));
            }
            foreach (var entity in entities)
            {
                Context.Entry(entity.Book).State = EntityState.Unchanged;
                Context.Entry(entity.User).State = EntityState.Unchanged;
                var found = await Context.Set<BookBorrow>().Where(item => item.Id == entity.Id).FirstOrDefaultAsync();
                if (found != null)
                {
                    Context.Set<BookBorrow>().Update(entity);
                }
                else
                {
                    Context.Set<BookBorrow>().Add(entity);
                }
            }
            await Context.SaveChangesAsync();
            return entities;
        }
    }
}
