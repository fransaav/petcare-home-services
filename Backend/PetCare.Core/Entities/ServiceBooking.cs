using System;

namespace PetCare.Core.Entities;

public class ServiceBooking
{
    public int Id { get; set; }
    public ServiceType Type { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime BookingDate { get; set; } // Representa el StartTime
    public DateTime EndTime { get; set; }
    public bool IsHomeVisit { get; set; }
    public decimal Price { get; set; }
    public decimal FinalPrice { get; set; }
    public string? Notes { get; set; }
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    
    // Foreign Keys
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;

    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser Owner { get; set; } = null!;

    public int? PromotionId { get; set; }
    public Promotion? Promotion { get; set; }

    public string? ProviderId { get; set; }
    public ApplicationUser? Provider { get; set; }
}
