using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using PetCare.Modules.Identity.Domain;
using PetCare.Modules.Pets.Domain;
using PetCare.Modules.Providers.Domain;
using PetCare.Modules.Services.Domain;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Billing.Domain;
using PetCare.Modules.Promotions.Domain;
using PetCare.Infrastructure.Data;

namespace PetCare.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProviderSchedulesController : ControllerBase
{
    private readonly PetCareDbContext _context;

    public ProviderSchedulesController(PetCareDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Proveedor")]
    [HttpPost]
    public async Task<IActionResult> CreateSchedule(ProviderSchedule schedule)
    {
        var providerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(providerId))
        {
            return Unauthorized();
        }
        
        var existingSchedule = await _context.ProviderSchedules
            .FirstOrDefaultAsync(s => s.ProviderId == providerId && s.DayOfWeek == schedule.DayOfWeek);

        if (existingSchedule != null)
        {
            return BadRequest("Ya tienes un horario configurado para este día.");
        }
        
        schedule.ProviderId = providerId;
        _context.ProviderSchedules.Add(schedule);
        await _context.SaveChangesAsync();
        return Ok(schedule);
    }

    [HttpGet]
    public async Task<IActionResult> GetSchedules()
    {
        var schedules = await _context.ProviderSchedules
            .Include(s => s.Provider)
            .Select(s => new
            {
                s.Id,
                s.DayOfWeek,
                s.StartTime,
                s.EndTime,
                s.ProviderId,
                ProviderName = s.Provider != null ? $"{s.Provider.FirstName} {s.Provider.LastName}" : "Desconocido"
            })
            .ToListAsync();
            
        return Ok(schedules);
    }

    [HttpGet("{providerId}/available-slots")]
    public async Task<IActionResult> GetAvailableSlots(string providerId, [FromQuery] DateTime date)
    {
        if (string.IsNullOrEmpty(providerId)) return BadRequest("ProviderId is required.");

        var dayOfWeek = date.DayOfWeek;
        var schedule = await _context.ProviderSchedules
            .FirstOrDefaultAsync(s => s.ProviderId == providerId && s.DayOfWeek == dayOfWeek);

        if (schedule == null)
        {
            return Ok(new List<string>()); // No works this day
        }

        // Get existing bookings for that provider on that day
        var startOfDay = date.Date;
        var endOfDay = date.Date.AddDays(1);
        
        var existingBookings = await _context.ServiceBookings
            .Where(b => b.ProviderId == providerId &&
                        b.Status != BookingStatus.Cancelled &&
                        b.Status != BookingStatus.Rejected &&
                        b.BookingDate >= startOfDay && 
                        b.BookingDate < endOfDay)
            .ToListAsync();

        var availableSlots = new List<string>();
        var currentTime = schedule.StartTime;

        while (currentTime + TimeSpan.FromHours(1) <= schedule.EndTime)
        {
            var slotStart = startOfDay.Add(currentTime);
            var slotEnd = slotStart.AddHours(1);

            bool isBooked = existingBookings.Any(b => 
                b.BookingDate < slotEnd && b.EndTime > slotStart);

            if (!isBooked)
            {
                availableSlots.Add(currentTime.ToString(@"hh\:mm"));
            }

            currentTime = currentTime.Add(TimeSpan.FromHours(1));
        }

        return Ok(availableSlots);
    }
}

