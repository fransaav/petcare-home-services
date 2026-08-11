using System.Threading.Tasks;
using MassTransit;
using PetCare.BuildingBlocks.Events;
using PetCare.Modules.Booking.Infrastructure;
using PetCare.BuildingBlocks.Enums;

namespace PetCare.Modules.Booking.Application.Consumers;

public class BookingConfirmedEventConsumer : IConsumer<BookingConfirmedEvent>
{
    private readonly BookingModuleDbContext _context;

    public BookingConfirmedEventConsumer(BookingModuleDbContext context)
    {
        _context = context;
    }

    public async Task Consume(ConsumeContext<BookingConfirmedEvent> context)
    {
        var booking = await _context.ServiceBookings.FindAsync(context.Message.BookingId);
        if (booking != null)
        {
            booking.Status = BookingStatus.Confirmed;
            await _context.SaveChangesAsync();
        }
    }
}
