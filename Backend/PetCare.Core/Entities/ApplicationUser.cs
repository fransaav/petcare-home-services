using Microsoft.AspNetCore.Identity;

namespace PetCare.Core.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Address { get; set; }
    
    // For Owners
    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    public ICollection<ServiceBooking> Bookings { get; set; } = new List<ServiceBooking>();

    // For Providers
    public string? ProviderType { get; set; } // Empleado, Contratista, Franquicia
    public string? City { get; set; } // e.g. "Madrid", "Barcelona"
}
