using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Pets.Domain;

namespace PetCare.Modules.Pets.Infrastructure;

public class PetsModuleDbContext : DbContext
{
    public PetsModuleDbContext(DbContextOptions<PetsModuleDbContext> options) : base(options)
    {
    }

    public DbSet<Pet> Pets { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("pets");
    }
}
