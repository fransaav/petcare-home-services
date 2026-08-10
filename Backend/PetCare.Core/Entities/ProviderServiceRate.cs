namespace PetCare.Core.Entities;

public class ProviderServiceRate
{
    public int Id { get; set; }
    
    public string ProviderId { get; set; } = string.Empty;
    public ApplicationUser Provider { get; set; } = null!;
    
    public ServiceType ServiceType { get; set; }
    
    public decimal Rate { get; set; }
}
