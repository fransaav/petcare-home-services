namespace PetCare.Modules.Pets.Domain;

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
    
    // Referencia al Owner (Identity)
    public string OwnerId { get; set; } = string.Empty;
}

