using Microsoft.EntityFrameworkCore;

namespace Contactly.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) {}


        public DbSet<Models.Domain.Contact> Contacts { get; set; }
    }
}
