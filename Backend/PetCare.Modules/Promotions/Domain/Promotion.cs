using System;

namespace PetCare.Modules.Promotions.Domain;

public class Promotion
{
    public int Id { get; set; }
    
    // The code the user enters (e.g., "BOGOTA20", "SUMMER50")
    public string Code { get; set; } = string.Empty;
    
    // Discount percentage (0 to 100)
    public decimal DiscountPercentage { get; set; }
    
    // Optional city scope. If null, it's a National promotion.
    public string? City { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public bool IsActive { get; set; } = true;
}

