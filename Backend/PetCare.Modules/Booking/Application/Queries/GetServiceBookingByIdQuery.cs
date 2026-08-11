using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Booking.Infrastructure;
using PetCare.Modules.Booking.Application.DTOs;

namespace PetCare.Modules.Booking.Application.Queries;

public class GetServiceBookingByIdQuery : IRequest<ServiceBookingResponseDto?>
{
    public int Id { get; set; }
}

public class GetServiceBookingByIdQueryHandler : IRequestHandler<GetServiceBookingByIdQuery, ServiceBookingResponseDto?>
{
    private readonly BookingModuleDbContext _bookingContext;

    public GetServiceBookingByIdQueryHandler(BookingModuleDbContext bookingContext)
    {
        _bookingContext = bookingContext;
    }

    public async Task<ServiceBookingResponseDto?> Handle(GetServiceBookingByIdQuery request, CancellationToken cancellationToken)
    {
        var b = await _bookingContext.ServiceBookings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (b == null)
        {
            return null;
        }

        return new ServiceBookingResponseDto
        {
            Id = b.Id,
            Type = b.Type.ToString(),
            Status = b.Status.ToString(),
            BookingDate = b.BookingDate,
            EndTime = b.EndTime,
            IsHomeVisit = b.IsHomeVisit,
            Price = b.Price,
            FinalPrice = b.FinalPrice,
            Notes = b.Notes,
            City = b.City,
            Address = b.Address,
            Latitude = b.Latitude,
            Longitude = b.Longitude,
            PetId = b.PetId,
            OwnerId = b.OwnerId,
            ProviderId = b.ProviderId,
            PaymentStatus = "Unknown"
        };
    }
}
