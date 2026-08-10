using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using PetCare.Api.DTOs;
using PetCare.Modules.Identity.Domain;
using PetCare.Modules.Pets.Domain;
using PetCare.Modules.Providers.Domain;
using PetCare.Modules.Services.Domain;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Billing.Domain;
using PetCare.Modules.Promotions.Domain;
using PetCare.Core.Interfaces;
using PetCare.Infrastructure.Data;

namespace PetCare.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ServiceBookingsController : ControllerBase
{
    private readonly PetCareDbContext _context;
    private readonly INotificationService _notificationService;

    public ServiceBookingsController(PetCareDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceBookingResponseDto>>> GetServiceBookings()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        bool isProvider = User.IsInRole("Proveedor");

        IQueryable<ServiceBooking> query = _context.ServiceBookings;

        if (isProvider)
        {
            query = query.Where(b => b.ProviderId == currentUserId);
        }
        else
        {
            query = query.Where(b => b.OwnerId == currentUserId);
        }

        var bookings = await query.ToListAsync();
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
            PaymentStatus = _context.Payments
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
        var b = await _context.ServiceBookings.FindAsync(id);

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
            PaymentStatus = await _context.Payments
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

        // 1. Check if provider works on this day and time
        var dayOfWeek = dto.BookingDate.DayOfWeek;
        var schedule = await _context.ProviderSchedules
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

        // 2. Check for overlapping bookings
        var hasOverlap = await _context.ServiceBookings
            .AnyAsync(b => b.ProviderId == dto.ProviderId &&
                           b.Status != BookingStatus.Cancelled &&
                           b.Status != BookingStatus.Rejected &&
                           b.BookingDate < dto.EndTime && 
                           b.EndTime > dto.BookingDate);

        if (hasOverlap)
        {
            return Conflict("The provider is already booked for the requested time slot.");
        }

        // 3. Fetch Provider's Service Rate
        var providerRate = await _context.ProviderServiceRates
            .FirstOrDefaultAsync(r => r.ProviderId == dto.ProviderId && r.ServiceType == dto.Type);

        if (providerRate == null)
        {
            return BadRequest("The selected provider does not offer this service or has not set a rate for it.");
        }

        decimal basePrice = providerRate.Rate;

        // 4. Process Promotion
        Promotion? appliedPromotion = null;
        decimal finalPrice = basePrice;

        if (!string.IsNullOrEmpty(dto.PromotionCode))
        {
            var now = DateTime.UtcNow;
            appliedPromotion = await _context.Promotions
                .FirstOrDefaultAsync(p => p.Code == dto.PromotionCode && p.IsActive && p.StartDate <= now && p.EndDate >= now);

            if (appliedPromotion == null)
            {
                return BadRequest("Invalid or expired promotion code.");
            }

            // Verify local scope
            if (!string.IsNullOrEmpty(appliedPromotion.City) && 
                !appliedPromotion.City.Equals(dto.City, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest($"This promotion is only valid for {appliedPromotion.City}.");
            }

            // Apply discount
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
            Status = BookingStatus.Pending // Default status
        };

        _context.ServiceBookings.Add(booking);
        await _context.SaveChangesAsync();

        // Send a synchronous confirmation notification (Option 1)
        await _notificationService.SendNotificationAsync(
            to: booking.OwnerId, // Dynamically set from Claims
            subject: "Your PetCare Booking is Confirmed!",
            body: $"Your booking for {booking.Type} on {booking.BookingDate} has been created successfully."
        );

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

        var booking = await _context.ServiceBookings.FindAsync(id);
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
            await _context.SaveChangesAsync();

            // Send notification about status update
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
        var booking = await _context.ServiceBookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        _context.ServiceBookings.Remove(booking);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ServiceBookingExists(int id)
    {
        return _context.ServiceBookings.Any(e => e.Id == id);
    }
}

