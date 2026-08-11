using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Booking.Infrastructure;
using PetCare.Modules.Booking.Application.DTOs;
using PetCare.Modules.Booking.Domain;

namespace PetCare.Modules.Booking.Application.Queries;

public class GetServiceBookingsQuery : IRequest<IEnumerable<ServiceBookingResponseDto>>
{
    public string CurrentUserId { get; set; } = string.Empty;
    public bool IsProvider { get; set; }
}

public class GetServiceBookingsQueryHandler : IRequestHandler<GetServiceBookingsQuery, IEnumerable<ServiceBookingResponseDto>>
{
    private readonly BookingModuleDbContext _bookingContext;

    public GetServiceBookingsQueryHandler(BookingModuleDbContext bookingContext)
    {
        _bookingContext = bookingContext;
    }

    public async Task<IEnumerable<ServiceBookingResponseDto>> Handle(GetServiceBookingsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<ServiceBooking> query = _bookingContext.ServiceBookings.AsNoTracking();

        if (request.IsProvider)
        {
            query = query.Where(b => b.ProviderId == request.CurrentUserId);
        }
        else
        {
            query = query.Where(b => b.OwnerId == request.CurrentUserId);
        }

        var bookings = await query.ToListAsync(cancellationToken);

        var response = bookings.Select(b => new ServiceBookingResponseDto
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
        });

        return response;
    }
}
