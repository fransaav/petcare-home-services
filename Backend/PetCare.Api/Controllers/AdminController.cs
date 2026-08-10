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
using System.ComponentModel.DataAnnotations;

namespace PetCare.Api.Controllers;

[Authorize(Roles = "Administrador")]
[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet("providers")]
    public async Task<IActionResult> GetProviders()
    {
        var providers = await _userManager.GetUsersInRoleAsync("Proveedor");
        var result = providers.Select(p => new
        {
            p.Id,
            p.Email,
            p.FirstName,
            p.LastName,
            p.PhoneNumber,
            p.City,
            p.ProviderType,
            p.Address
        });

        return Ok(result);
    }

    [HttpPost("providers")]
    public async Task<IActionResult> CreateProvider([FromBody] CreateProviderAdminRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Address = request.Address,
            PhoneNumber = request.PhoneNumber,
            City = request.City,
            ProviderType = request.ProviderType
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Proveedor");
            await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Proveedor"));
            
            return Ok(new { message = "Provider created successfully." });
        }

        return BadRequest(result.Errors);
    }

    [HttpPut("providers/{id}")]
    public async Task<IActionResult> UpdateProvider(string id, [FromBody] UpdateProviderAdminRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound(new { message = "Provider not found." });

        // Ensure we are only updating a provider
        var isProvider = await _userManager.IsInRoleAsync(user, "Proveedor");
        if (!isProvider)
            return BadRequest(new { message = "User is not a provider." });

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Address = request.Address;
        user.PhoneNumber = request.PhoneNumber;
        user.City = request.City;
        user.ProviderType = request.ProviderType;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            return Ok(new { message = "Provider updated successfully." });
        }

        return BadRequest(result.Errors);
    }
}

public class CreateProviderAdminRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
    
    [Required]
    public string Password { get; set; } = null!;
    
    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;

    [Required]
    public string Address { get; set; } = null!;

    [Required]
    public string PhoneNumber { get; set; } = null!;

    [Required]
    public string City { get; set; } = null!;

    [Required]
    public string ProviderType { get; set; } = null!; // Empleado, Contratista, Franquicia
}

public class UpdateProviderAdminRequest
{
    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;

    [Required]
    public string Address { get; set; } = null!;

    [Required]
    public string PhoneNumber { get; set; } = null!;

    [Required]
    public string City { get; set; } = null!;

    [Required]
    public string ProviderType { get; set; } = null!;
}

