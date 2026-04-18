using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WebP.Domains;

namespace WebP.Db
{
    public class ContextBase<T> : DbContext where T : EntityBase
    {
        private readonly IConfiguration _configuration;

        public ContextBase(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));
        }

        public virtual DbSet<T> Entities { get; }

    }
}
