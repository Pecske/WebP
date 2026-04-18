using Microsoft.EntityFrameworkCore;
using WebP.Domains;

namespace WebP.Db
{
    public class BookContext : ContextBase<Book>
    {
        public BookContext(IConfiguration configuration) : base(configuration)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().ToTable("Book");
        }

        public override DbSet<Book> Entities => Set<Book>();
    }
}
