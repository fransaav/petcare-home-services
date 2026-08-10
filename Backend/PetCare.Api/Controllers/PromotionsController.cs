using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCare.Modules.Promotions.Domain;
using PetCare.Modules.Promotions.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace PetCare.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PromotionsController : ControllerBase
{
    private readonly PromotionsModuleDbContext _context;

    public PromotionsController(PromotionsModuleDbContext context)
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
