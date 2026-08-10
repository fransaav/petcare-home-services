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
public class ProviderRatesController : ControllerBase
{
    private readonly PetCareDbContext _context;

    public ProviderRatesController(PetCareDbContext context)
    {
        _context = context;
    }

    [HttpGet("{providerId}")]
    public async Task<IActionResult> GetProviderRates(string providerId)
    {
        var rates = await _context.ProviderServiceRates
            .Where(r => r.ProviderId == providerId)
            .ToListAsync();
            
        return Ok(rates);
    }

    [Authorize(Roles = "Proveedor")]
    [HttpPost]
    public async Task<IActionResult> SetProviderRate([FromBody] ProviderServiceRateDto dto)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

        var existingRate = await _context.ProviderServiceRates
            .FirstOrDefaultAsync(r => r.ProviderId == currentUserId && r.ServiceType == dto.ServiceType);

        if (existingRate != null)
        {
            existingRate.Rate = dto.Rate;
        }
        else
        {
            _context.ProviderServiceRates.Add(new ProviderServiceRate
            {
                ProviderId = currentUserId,
                ServiceType = dto.ServiceType,
                Rate = dto.Rate
            });
        }

        await _context.SaveChangesAsync();
        return Ok();
    }
}

public class ProviderServiceRateDto
{
    public ServiceType ServiceType { get; set; }
    public decimal Rate { get; set; }
}

