using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Billing.Domain;

namespace PetCare.Modules.Billing.Infrastructure;

public class BillingModuleDbContext : DbContext
{
    public BillingModuleDbContext(DbContextOptions<BillingModuleDbContext> options) : base(options)
    {
    }

    public DbSet<Payment> Payments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("billing");
    }
}
