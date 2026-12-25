using Microsoft.EntityFrameworkCore;

namespace SalonApp.Data.Context;

public class SalonDbContext(DbContextOptions<SalonDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SalonDbContext).Assembly);
}
