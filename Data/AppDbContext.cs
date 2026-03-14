using Microsoft.EntityFrameworkCore;

namespace TodoApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Notice we do NOT have any DbSet properties here!
    // We only use this context to manage the SQLite connection.
}
