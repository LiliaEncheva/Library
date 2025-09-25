using Microsoft.EntityFrameworkCore;

namespace Library.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Entities.Book> Books { get; set; }
    }
}
