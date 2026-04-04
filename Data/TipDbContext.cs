using Microsoft.EntityFrameworkCore;

namespace New_folder__2_.Data;

// DbContext is the EF Core class that represents your database connection.
// Each DbSet<T> property = one table in the database.
public class TipDbContext : DbContext
{
    public TipDbContext(DbContextOptions<TipDbContext> options) : base(options) { }

    // EF Core will create a "TipRecords" table based on the TipRecord entity.
    public DbSet<TipRecord> TipRecords => Set<TipRecord>();
}
