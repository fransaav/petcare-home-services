using System.Threading.Tasks;
using MassTransit;
using PetCare.BuildingBlocks.Events;
using PetCare.Modules.Booking.Infrastructure;
using PetCare.BuildingBlocks.Enums;

namespace PetCare.Modules.Booking.Application.Consumers;

public class BookingCancelledEventConsumer : IConsumer<BookingCancelledEvent>
{
    private readonly BookingModuleDbContext _context;

    public BookingCancelledEventConsumer(BookingModuleDbContext context)
    {
        _context = context;
    }

    public async Task Consume(ConsumeContext<BookingCancelledEvent> context)
    {
        var booking = await _context.ServiceBookings.FindAsync(context.Message.BookingId);
        if (booking != null)
        {
            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();
        }
    }
}
