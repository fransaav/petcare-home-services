using System;

namespace PetCare.Modules.Providers.Domain;

public class ProviderSchedule
{
    public int Id { get; set; }
    
    public DayOfWeek DayOfWeek { get; set; }
    
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    // Referencia al Proveedor (Identity)
    public string ProviderId { get; set; } = string.Empty;
}

