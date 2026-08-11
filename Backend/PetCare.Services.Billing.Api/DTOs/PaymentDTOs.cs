namespace PetCare.Api.DTOs;

public class CreatePaymentDto
{
    public int ServiceBookingId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string PaymentMethodId { get; set; } = string.Empty;
}

public class PaymentResponseDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? GatewayTransactionId { get; set; }
    public int ServiceBookingId { get; set; }
}
