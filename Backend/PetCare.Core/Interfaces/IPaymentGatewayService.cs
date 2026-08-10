using System.Threading.Tasks;

namespace PetCare.Core.Interfaces;

public class PaymentResult
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? ErrorMessage { get; set; }
}

public interface IPaymentGatewayService
{
    Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency, string paymentMethodId);
    Task<bool> RefundPaymentAsync(string gatewayTransactionId);
}
