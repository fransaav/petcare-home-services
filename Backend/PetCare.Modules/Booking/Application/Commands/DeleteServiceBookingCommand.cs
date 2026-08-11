using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PetCare.Modules.Booking.Infrastructure;

namespace PetCare.Modules.Booking.Application.Commands;

public class DeleteServiceBookingCommand : IRequest<bool>
{
    public int Id { get; set; }
}

public class DeleteServiceBookingCommandHandler : IRequestHandler<DeleteServiceBookingCommand, bool>
{
    private readonly BookingModuleDbContext _bookingContext;

    public DeleteServiceBookingCommandHandler(BookingModuleDbContext bookingContext)
    {
        _bookingContext = bookingContext;
    }

    public async Task<bool> Handle(DeleteServiceBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await _bookingContext.ServiceBookings.FindAsync(new object[] { request.Id }, cancellationToken);
        if (booking == null)
        {
            return false;
        }

        _bookingContext.ServiceBookings.Remove(booking);
        await _bookingContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
