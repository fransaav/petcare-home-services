using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Identity.Domain;
using PetCare.Modules.Pets.Domain;
using PetCare.Modules.Providers.Domain;
using PetCare.Modules.Services.Domain;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Billing.Domain;
using PetCare.Modules.Promotions.Domain;
using PetCare.Infrastructure.Data;

using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace PetCare.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PromotionsController : ControllerBase
{
    private readonly PetCareDbContext _context;

    public PromotionsController(PetCareDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Authorize(Roles = "Proveedor")]
    public async Task<IActionResult> CreatePromotion(Promotion promotion)
    {
        _context.Promotions.Add(promotion);
        await _context.SaveChangesAsync();
        return Ok(promotion);
    }

    [HttpGet]
    public async Task<IActionResult> GetPromotions()
    {
        return Ok(await _context.Promotions.ToListAsync());
    }
}

