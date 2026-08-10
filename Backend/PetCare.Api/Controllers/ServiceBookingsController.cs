using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using PetCare.Modules.Booking.Application.DTOs;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Promotions.Domain;
using PetCare.Core.Interfaces;
using PetCare.Modules.Booking.Infrastructure;
using PetCare.Modules.Billing.Infrastructure;
using PetCare.Modules.Providers.Infrastructure;
using PetCare.Modules.Promotions.Infrastructure;
using PetCare.BuildingBlocks.Enums;
using MassTransit;
using PetCare.BuildingBlocks.Events;

namespace PetCare.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ServiceBookingsController : ControllerBase
{
    private readonly BookingModuleDbContext _bookingContext;
    private readonly BillingModuleDbContext _billingContext;
    private readonly ProvidersModuleDbContext _providersContext;
    private readonly PromotionsModuleDbContext _promotionsContext;
    private readonly INotificationService _notificationService;
    private readonly IPublishEndpoint _publishEndpoint;

    public ServiceBookingsController(
        BookingModuleDbContext bookingContext, 
        BillingModuleDbContext billingContext,
        ProvidersModuleDbContext providersContext,
        PromotionsModuleDbContext promotionsContext,
        INotificationService notificationService,
        IPublishEndpoint publishEndpoint)
    {
        _bookingContext = bookingContext;
        _billingContext = billingContext;
        _providersContext = providersContext;
        _promotionsContext = promotionsContext;
        _notificationService = notificationService;
        _publishEndpoint = publishEndpoint;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceBookingResponseDto>>> GetServiceBookings()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        bool isProvider = User.IsInRole("Proveedor");

        IQueryable<ServiceBooking> query = _bookingContext.ServiceBookings;

        if (isProvider)
        {
            query = query.Where(b => b.ProviderId == currentUserId);
        }
        else
        {
            query = query.Where(b => b.OwnerId == currentUserId);
        }

        var bookings = await query.ToListAsync();
        
        var bookingIds = bookings.Select(b => b.Id).ToList();
        var payments = await _billingContext.Payments
            .Where(p => bookingIds.Contains(p.ServiceBookingId))
            .ToListAsync();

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
            PaymentStatus = payments
                .Where(p => p.ServiceBookingId == b.Id)
                .OrderByDescending(p => p.Date)
                .Select(p => p.Status)
                .FirstOrDefault() ?? "None"
        });

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceBookingResponseDto>> GetServiceBooking(int id)
    {
        var b = await _bookingContext.ServiceBookings.FindAsync(id);

        if (b == null)
        {
            return NotFound();
        }

        var response = new ServiceBookingResponseDto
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
            PaymentStatus = await _billingContext.Payments
                .Where(p => p.ServiceBookingId == b.Id)
                .OrderByDescending(p => p.Date)
                .Select(p => p.Status)
                .FirstOrDefaultAsync() ?? "None"
        };

        return response;
    }

    [HttpPost]
    public async Task<ActionResult<ServiceBookingResponseDto>> CreateServiceBooking(CreateServiceBookingDto dto)
    {
        if (string.IsNullOrEmpty(dto.ProviderId))
        {
            return BadRequest("ProviderId is required to verify availability.");
        }

        var dayOfWeek = dto.BookingDate.DayOfWeek;
        var schedule = await _providersContext.ProviderSchedules
            .FirstOrDefaultAsync(s => s.ProviderId == dto.ProviderId && s.DayOfWeek == dayOfWeek);

        if (schedule == null)
        {
            return BadRequest("Provider does not work on this day.");
        }

        var requestedStartTime = dto.BookingDate.TimeOfDay;
        var requestedEndTime = dto.EndTime.TimeOfDay;

        if (requestedStartTime < schedule.StartTime || requestedEndTime > schedule.EndTime)
        {
            return BadRequest($"Provider working hours are from {schedule.StartTime} to {schedule.EndTime}.");
        }

        var hasOverlap = await _bookingContext.ServiceBookings
            .AnyAsync(b => b.ProviderId == dto.ProviderId &&
                           b.Status != BookingStatus.Cancelled &&
                           b.Status != BookingStatus.Rejected &&
                           b.BookingDate < dto.EndTime && 
                           b.EndTime > dto.BookingDate);

        if (hasOverlap)
        {
            return Conflict("The provider is already booked for the requested time slot.");
        }

        var providerRate = await _providersContext.ProviderServiceRates
            .FirstOrDefaultAsync(r => r.ProviderId == dto.ProviderId && r.ServiceType == dto.Type);

        if (providerRate == null)
        {
            return BadRequest("The selected provider does not offer this service or has not set a rate for it.");
        }

        decimal basePrice = providerRate.Rate;

        Promotion? appliedPromotion = null;
        decimal finalPrice = basePrice;

        if (!string.IsNullOrEmpty(dto.PromotionCode))
        {
            var now = DateTime.UtcNow;
            appliedPromotion = await _promotionsContext.Promotions
                .FirstOrDefaultAsync(p => p.Code == dto.PromotionCode && p.IsActive && p.StartDate <= now && p.EndDate >= now);

            if (appliedPromotion == null)
            {
                return BadRequest("Invalid or expired promotion code.");
            }

            if (!string.IsNullOrEmpty(appliedPromotion.City) && 
                !appliedPromotion.City.Equals(dto.City, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest($"This promotion is only valid for {appliedPromotion.City}.");
            }

            finalPrice = basePrice - (basePrice * (appliedPromotion.DiscountPercentage / 100));
        }

        var booking = new ServiceBooking
        {
            Type = dto.Type,
            BookingDate = dto.BookingDate,
            EndTime = dto.EndTime,
            IsHomeVisit = dto.IsHomeVisit,
            Price = basePrice,
            FinalPrice = finalPrice,
            Notes = dto.Notes,
            City = dto.City,
            Address = dto.Address,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            PetId = dto.PetId,
            OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty,
            ProviderId = dto.ProviderId,
            PromotionId = appliedPromotion?.Id,
            Status = BookingStatus.Pending
        };

        _bookingContext.ServiceBookings.Add(booking);
        await _bookingContext.SaveChangesAsync();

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
        });

        var response = new ServiceBookingResponseDto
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

        return CreatedAtAction(nameof(GetServiceBooking), new { id = booking.Id }, response);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateServiceBookingStatus(int id, UpdateServiceBookingDto dto)
    {
        if (id != dto.Id)
        {
            return BadRequest();
        }

        var booking = await _bookingContext.ServiceBookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        booking.Status = dto.Status;
        if (dto.ProviderId != null)
        {
            booking.ProviderId = dto.ProviderId;
        }

        try
        {
            await _bookingContext.SaveChangesAsync();

            await _notificationService.SendNotificationAsync(
                to: booking.OwnerId,
                subject: $"Your PetCare Booking Status Updated to {booking.Status}",
                body: $"Your booking for {booking.Type} has been updated to {booking.Status}."
            );
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ServiceBookingExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteServiceBooking(int id)
    {
        var booking = await _bookingContext.ServiceBookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        _bookingContext.ServiceBookings.Remove(booking);
        await _bookingContext.SaveChangesAsync();

        return NoContent();
    }

    private bool ServiceBookingExists(int id)
    {
        return _bookingContext.ServiceBookings.Any(e => e.Id == id);
    }
}
