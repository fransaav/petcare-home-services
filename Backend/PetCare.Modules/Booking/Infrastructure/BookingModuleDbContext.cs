using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Booking.Domain;

namespace PetCare.Modules.Booking.Infrastructure;

public class BookingModuleDbContext : DbContext
{
    public BookingModuleDbContext(DbContextOptions<BookingModuleDbContext> options) : base(options)
    {
    }

    public DbSet<ServiceBooking> ServiceBookings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("booking");
    }
}
