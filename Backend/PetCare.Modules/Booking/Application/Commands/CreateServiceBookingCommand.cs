using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Booking.Infrastructure;
using PetCare.Modules.Promotions.Domain;
using PetCare.Modules.Promotions.Infrastructure;
using PetCare.Modules.Providers.Infrastructure;
using PetCare.Core.Interfaces;
using MassTransit;
using PetCare.BuildingBlocks.Enums;
using PetCare.BuildingBlocks.Events;
using PetCare.Modules.Booking.Application.DTOs;

namespace PetCare.Modules.Booking.Application.Commands;

public class CreateServiceBookingCommand : IRequest<ServiceBookingResponseDto>
{
    public ServiceType Type { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsHomeVisit { get; set; }
    public decimal Price { get; set; }
    public string? Notes { get; set; }
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? PromotionCode { get; set; }
    public int PetId { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string ProviderId { get; set; } = string.Empty;
}

public class CreateServiceBookingCommandHandler : IRequestHandler<CreateServiceBookingCommand, ServiceBookingResponseDto>
{
    private readonly BookingModuleDbContext _bookingContext;
    private readonly ProvidersModuleDbContext _providersContext;
    private readonly PromotionsModuleDbContext _promotionsContext;
    private readonly INotificationService _notificationService;
    private readonly IPublishEndpoint _publishEndpoint;

    public CreateServiceBookingCommandHandler(
        BookingModuleDbContext bookingContext,
        ProvidersModuleDbContext providersContext,
        PromotionsModuleDbContext promotionsContext,
        INotificationService notificationService,
        IPublishEndpoint publishEndpoint)
    {
        _bookingContext = bookingContext;
        _providersContext = providersContext;
        _promotionsContext = promotionsContext;
        _notificationService = notificationService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<ServiceBookingResponseDto> Handle(CreateServiceBookingCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.ProviderId))
        {
            throw new ArgumentException("ProviderId is required to verify availability.");
        }

        var dayOfWeek = request.BookingDate.DayOfWeek;
        var schedule = await _providersContext.ProviderSchedules
            .FirstOrDefaultAsync(s => s.ProviderId == request.ProviderId && s.DayOfWeek == dayOfWeek, cancellationToken);

        if (schedule == null)
        {
            throw new InvalidOperationException("Provider does not work on this day.");
        }

        var requestedStartTime = request.BookingDate.TimeOfDay;
        var requestedEndTime = request.EndTime.TimeOfDay;

        if (requestedStartTime < schedule.StartTime || requestedEndTime > schedule.EndTime)
        {
            throw new InvalidOperationException($"Provider working hours are from {schedule.StartTime} to {schedule.EndTime}.");
        }

        var hasOverlap = await _bookingContext.ServiceBookings
            .AnyAsync(b => b.ProviderId == request.ProviderId &&
                           b.Status != BookingStatus.Cancelled &&
                           b.Status != BookingStatus.Rejected &&
                           b.BookingDate < request.EndTime && 
                           b.EndTime > request.BookingDate, cancellationToken);

        if (hasOverlap)
        {
            throw new InvalidOperationException("The provider is already booked for the requested time slot.");
        }

        var providerRate = await _providersContext.ProviderServiceRates
            .FirstOrDefaultAsync(r => r.ProviderId == request.ProviderId && r.ServiceType == request.Type, cancellationToken);

        if (providerRate == null)
        {
            throw new InvalidOperationException("The selected provider does not offer this service or has not set a rate for it.");
        }

        decimal basePrice = providerRate.Rate;
        Promotion? appliedPromotion = null;
        decimal finalPrice = basePrice;

        if (!string.IsNullOrEmpty(request.PromotionCode))
        {
            var now = DateTime.UtcNow;
            appliedPromotion = await _promotionsContext.Promotions
                .FirstOrDefaultAsync(p => p.Code == request.PromotionCode && p.IsActive && p.StartDate <= now && p.EndDate >= now, cancellationToken);

            if (appliedPromotion == null)
            {
                throw new InvalidOperationException("Invalid or expired promotion code.");
            }

            if (!string.IsNullOrEmpty(appliedPromotion.City) && 
                !appliedPromotion.City.Equals(request.City, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"This promotion is only valid for {appliedPromotion.City}.");
            }

            finalPrice = basePrice - (basePrice * (appliedPromotion.DiscountPercentage / 100));
        }

        var booking = new ServiceBooking
        {
            Type = request.Type,
            BookingDate = request.BookingDate,
            EndTime = request.EndTime,
            IsHomeVisit = request.IsHomeVisit,
            Price = basePrice,
            FinalPrice = finalPrice,
            Notes = request.Notes,
            City = request.City,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            PetId = request.PetId,
            OwnerId = request.OwnerId,
            ProviderId = request.ProviderId,
            PromotionId = appliedPromotion?.Id,
            Status = BookingStatus.Pending
        };

        _bookingContext.ServiceBookings.Add(booking);
        await _bookingContext.SaveChangesAsync(cancellationToken);

        await _notificationService.SendNotificationAsync(
            to: booking.OwnerId,
            subject: "Your PetCare Booking is Confirmed!",
            body: $"Your booking for {booking.Type} on {booking.BookingDate} has been created successfully."
        );

        await _publishEndpoint.Publish(new BookingCreatedEvent
        {
            BookingId = booking.Id,
            PetId = booking.PetId,
            ServiceType = booking.Type.ToString(),
            Price = booking.FinalPrice
        }, cancellationToken);

        return new ServiceBookingResponseDto
        {
            Id = booking.Id,
            Type = booking.Type.ToString(),
            Status = booking.Status.ToString(),
            BookingDate = booking.BookingDate,
            EndTime = booking.EndTime,
            IsHomeVisit = booking.IsHomeVisit,
            Price = booking.Price,
            FinalPrice = booking.FinalPrice,
            Notes = booking.Notes,
            City = booking.City,
            Address = booking.Address,
            Latitude = booking.Latitude,
            Longitude = booking.Longitude,
            PetId = booking.PetId,
            OwnerId = booking.OwnerId,
            ProviderId = booking.ProviderId,
            PaymentStatus = "None"
        };
    }
}
