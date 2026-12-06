using Microsoft.EntityFrameworkCore;

namespace LibraryMgmtSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // add database tables here later as DbSet properties, e.g.:
    // public DbSet<Book> Books { get; set; }
}
