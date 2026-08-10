using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Providers.Domain;

namespace PetCare.Modules.Providers.Infrastructure;

public class ProvidersModuleDbContext : DbContext
{
    public ProvidersModuleDbContext(DbContextOptions<ProvidersModuleDbContext> options) : base(options)
    {
    }

    public DbSet<ProviderSchedule> ProviderSchedules { get; set; } = null!;
    public DbSet<ProviderServiceRate> ProviderServiceRates { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("providers");
    }
}
