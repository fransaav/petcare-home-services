using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PetCare.Modules.Identity.Domain;
using PetCare.Modules.Pets.Domain;
using PetCare.Modules.Providers.Domain;
using PetCare.Modules.Services.Domain;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Billing.Domain;
using PetCare.Modules.Promotions.Domain;
using System.Security.Claims;

namespace PetCare.Api.Controllers;

[Authorize(Roles = "Proveedor")]
[ApiController]
[Route("api/[controller]")]
public class ProviderProfileController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ProviderProfileController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(currentUserId!);
        
        if (user == null) return NotFound();

        return Ok(new
        {
            user.ProviderType,
            user.City
        });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(currentUserId!);
        
        if (user == null) return NotFound();

        user.ProviderType = request.ProviderType;
        user.City = request.City;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            return Ok(new { message = "Profile updated successfully" });
        }

        return BadRequest(result.Errors);
    }
}

public class UpdateProfileRequest
{
    public string? ProviderType { get; set; }
    public string? City { get; set; }
}

