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
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Role>().ToTable("Role");
            modelBuilder.Entity<EndpointRole>().ToTable("EndpointRole");
            modelBuilder.Entity<UserRole>().ToTable("UserRole");
            modelBuilder.Entity<BookBorrow>().ToTable("BookBorrow");
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<EndpointRole> EndpointRoles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<BookBorrow> BookBorrows { get; set; }
    }
}
