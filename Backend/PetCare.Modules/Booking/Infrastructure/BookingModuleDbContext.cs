using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Booking.Sagas;

namespace PetCare.Modules.Booking.Infrastructure;

public class BookingModuleDbContext : DbContext
{
    public BookingModuleDbContext(DbContextOptions<BookingModuleDbContext> options) : base(options)
    {
    }

    public DbSet<ServiceBooking> ServiceBookings { get; set; } = null!;
    public DbSet<BookingState> BookingStates { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("booking");
        builder.ApplyConfiguration(new BookingStateMap());
    }
}
