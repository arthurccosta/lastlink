using Microsoft.EntityFrameworkCore;

namespace LastLink.Anticipation.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Domain.Entities.Anticipation> Anticipations => Set<Domain.Entities.Anticipation>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
