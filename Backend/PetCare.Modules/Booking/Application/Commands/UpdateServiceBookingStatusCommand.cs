using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Booking.Infrastructure;
using PetCare.Core.Interfaces;
using PetCare.BuildingBlocks.Enums;
using PetCare.Modules.Booking.Application.DTOs;

namespace PetCare.Modules.Booking.Application.Commands;

public class UpdateServiceBookingStatusCommand : IRequest<bool>
{
    public int Id { get; set; }
    public BookingStatus Status { get; set; }
    public string? ProviderId { get; set; }
}

public class UpdateServiceBookingStatusCommandHandler : IRequestHandler<UpdateServiceBookingStatusCommand, bool>
{
    private readonly BookingModuleDbContext _bookingContext;
    private readonly INotificationService _notificationService;

    public UpdateServiceBookingStatusCommandHandler(
        BookingModuleDbContext bookingContext,
        INotificationService notificationService)
    {
        _bookingContext = bookingContext;
        _notificationService = notificationService;
    }

    public async Task<bool> Handle(UpdateServiceBookingStatusCommand request, CancellationToken cancellationToken)
    {
        var booking = await _bookingContext.ServiceBookings.FindAsync(new object[] { request.Id }, cancellationToken);
        if (booking == null)
        {
            return false;
        }

        booking.Status = request.Status;
        if (request.ProviderId != null)
        {
            booking.ProviderId = request.ProviderId;
        }

        try
        {
            await _bookingContext.SaveChangesAsync(cancellationToken);

            await _notificationService.SendNotificationAsync(
                to: booking.OwnerId,
                subject: $"Your PetCare Booking Status Updated to {booking.Status}",
                body: $"Your booking for {booking.Type} has been updated to {booking.Status}."
            );
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _bookingContext.ServiceBookings.AnyAsync(e => e.Id == request.Id, cancellationToken))
            {
                return false;
            }
            else
            {
                throw;
            }
        }

        return true;
    }
}
