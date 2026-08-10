namespace PetCare.Api.DTOs;

public class CreatePetDto
{
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public int Age { get; set; }
    public string? SpecialRequirements { get; set; }
    public bool HasVaccinationRecord { get; set; }
    public string OwnerId { get; set; } = string.Empty;
}

public class UpdatePetDto : CreatePetDto
{
    public int Id { get; set; }
}

public class PetResponseDto : UpdatePetDto
{
    public string? VaccinationRecordUrl { get; set; }
}
