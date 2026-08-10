using System;
using PetCare.Modules.Booking.Domain;
using PetCare.BuildingBlocks.Enums;

namespace PetCare.Modules.Booking.Application.DTOs;

public class CreateServiceBookingDto
{
    public ServiceType Type { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsHomeVisit { get; set; }
    public decimal Price { get; set; }
    public string? Notes { get; set; }
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? PromotionCode { get; set; }
    
    public int PetId { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string ProviderId { get; set; } = string.Empty;
}

public class UpdateServiceBookingDto
{
    public int Id { get; set; }
    public BookingStatus Status { get; set; }
    public string? ProviderId { get; set; }
    // Other fields can be added if we want to allow updating date, notes, etc.
}

public class ServiceBookingResponseDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsHomeVisit { get; set; }
    public decimal Price { get; set; }
    public decimal FinalPrice { get; set; }
    public string? Notes { get; set; }
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int PetId { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string? ProviderId { get; set; }
    public string PaymentStatus { get; set; } = "None";
}
