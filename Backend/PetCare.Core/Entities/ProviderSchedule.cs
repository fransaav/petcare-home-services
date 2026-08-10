using System;

namespace PetCare.Core.Entities;

public class ProviderSchedule
{
    public int Id { get; set; }
    
    public DayOfWeek DayOfWeek { get; set; }
    
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    // Foreign Key
    public string ProviderId { get; set; } = string.Empty;
    public ApplicationUser? Provider { get; set; }
}
