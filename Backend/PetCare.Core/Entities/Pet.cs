namespace PetCare.Core.Entities;

public class Pet
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public int Age { get; set; }
    public string? SpecialRequirements { get; set; }
    public bool HasVaccinationRecord { get; set; }
    public string? VaccinationRecordUrl { get; set; }
    
    // Foreign Key
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser Owner { get; set; } = null!;
}
