using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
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

[Authorize(Roles = "Dueño")]
[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly PetCareDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public PetsController(PetCareDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PetResponseDto>>> GetPets()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var pets = await _context.Pets.Where(p => p.OwnerId == currentUserId).ToListAsync();
        var response = pets.Select(p => new PetResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Species = p.Species,
            Breed = p.Breed,
            Age = p.Age,
            SpecialRequirements = p.SpecialRequirements,
            HasVaccinationRecord = p.HasVaccinationRecord,
            VaccinationRecordUrl = p.VaccinationRecordUrl,
            OwnerId = p.OwnerId
        });
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PetResponseDto>> GetPet(int id)
    {
        var p = await _context.Pets.FindAsync(id);

        if (p == null)
        {
            return NotFound();
        }

        var response = new PetResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Species = p.Species,
            Breed = p.Breed,
            Age = p.Age,
            SpecialRequirements = p.SpecialRequirements,
            HasVaccinationRecord = p.HasVaccinationRecord,
            VaccinationRecordUrl = p.VaccinationRecordUrl,
            OwnerId = p.OwnerId
        };

        return response;
    }

    [HttpPost]
    public async Task<ActionResult<PetResponseDto>> CreatePet(CreatePetDto dto)
    {
        var pet = new Pet
        {
            Name = dto.Name,
            Species = dto.Species,
            Breed = dto.Breed,
            Age = dto.Age,
            SpecialRequirements = dto.SpecialRequirements,
            HasVaccinationRecord = dto.HasVaccinationRecord,
            OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty
        };

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        var response = new PetResponseDto
        {
            Id = pet.Id,
            Name = pet.Name,
            Species = pet.Species,
            Breed = pet.Breed,
            Age = pet.Age,
            SpecialRequirements = pet.SpecialRequirements,
            HasVaccinationRecord = pet.HasVaccinationRecord,
            VaccinationRecordUrl = pet.VaccinationRecordUrl,
            OwnerId = pet.OwnerId
        };

        return CreatedAtAction(nameof(GetPet), new { id = pet.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePet(int id, UpdatePetDto dto)
    {
        if (id != dto.Id)
        {
            return BadRequest();
        }

        var pet = await _context.Pets.FindAsync(id);
        if (pet == null)
        {
            return NotFound();
        }

        pet.Name = dto.Name;
        pet.Species = dto.Species;
        pet.Breed = dto.Breed;
        pet.Age = dto.Age;
        pet.SpecialRequirements = dto.SpecialRequirements;
        pet.HasVaccinationRecord = dto.HasVaccinationRecord;
        // Don't update OwnerId to what DTO says, keep it or use the logged in user's
        // pet.OwnerId = dto.OwnerId;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PetExists(id))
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

    [HttpPost("{id}/vaccination-record")]
    public async Task<IActionResult> UploadVaccinationRecord(int id, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is empty or not provided.");
        }

        var pet = await _context.Pets.FindAsync(id);
        if (pet == null)
        {
            return NotFound("Pet not found.");
        }

        using (var stream = file.OpenReadStream())
        {
            var fileUrl = await _fileStorageService.UploadFileAsync(stream, file.FileName, file.ContentType);
            
            pet.VaccinationRecordUrl = fileUrl;
            pet.HasVaccinationRecord = true;
            
            await _context.SaveChangesAsync();

            return Ok(new { Url = fileUrl });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePet(int id)
    {
        var pet = await _context.Pets.FindAsync(id);
        if (pet == null)
        {
            return NotFound();
        }

        _context.Pets.Remove(pet);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool PetExists(int id)
    {
        return _context.Pets.Any(e => e.Id == id);
    }
}

