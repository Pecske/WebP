using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WebP.Domains;

namespace WebP.Db
{
    public class LibraryContext : ContextBase
    {
        public LibraryContext(IConfiguration configuration) : base(configuration)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().ToTable("Book");
        }

        public DbSet<Book> Books { get; set; }
    }
}
