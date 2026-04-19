using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WebP.Domains;

namespace WebP.Db
{
    public class ContextBase : DbContext
    {
        protected readonly IConfiguration _configuration;

        public ContextBase(IConfiguration configuration)
        {
            _configuration = configuration;
        }
    }
}
