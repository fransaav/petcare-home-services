using System;

namespace PetCare.Core.Entities;

public class Payment
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = "Pending"; // e.g. Pending, Succeeded, Failed
    public string? GatewayTransactionId { get; set; } 
    
    // Foreign Key to the booking this payment is for
    public int ServiceBookingId { get; set; }
    public ServiceBooking ServiceBooking { get; set; } = null!;
}
