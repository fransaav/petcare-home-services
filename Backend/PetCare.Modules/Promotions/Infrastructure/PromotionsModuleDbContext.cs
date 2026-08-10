using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Promotions.Domain;

namespace PetCare.Modules.Promotions.Infrastructure;

public class PromotionsModuleDbContext : DbContext
{
    public PromotionsModuleDbContext(DbContextOptions<PromotionsModuleDbContext> options) : base(options)
    {
    }

    public DbSet<Promotion> Promotions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("promotions");
    }
}
