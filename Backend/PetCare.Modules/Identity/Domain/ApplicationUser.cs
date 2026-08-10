using Microsoft.AspNetCore.Identity;

namespace PetCare.Modules.Identity.Domain;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Address { get; set; }
    
    // Las listas de Mascotas y Reservas ya no están acopladas a la entidad Identity.

    // For Providers
    public string? ProviderType { get; set; } // Empleado, Contratista, Franquicia
    public string? City { get; set; } // e.g. "Madrid", "Barcelona"
}

