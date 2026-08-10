namespace PetCare.Modules.Providers.Domain;
using PetCare.BuildingBlocks.Enums;
public class ProviderServiceRate
{
    public int Id { get; set; }
    
    public string ProviderId { get; set; } = string.Empty;
    
    public ServiceType ServiceType { get; set; }
    
    public decimal Rate { get; set; }
}

