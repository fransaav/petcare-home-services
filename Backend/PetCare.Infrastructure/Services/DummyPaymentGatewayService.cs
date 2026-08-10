using System;
using System.Threading.Tasks;
using PetCare.Core.Interfaces;

namespace PetCare.Infrastructure.Services;

public class DummyPaymentGatewayService : IPaymentGatewayService
{
    public Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency, string paymentMethodId)
    {
        // Simulate external payment gateway processing
        // In a real scenario, this would call Stripe API or similar
        return Task.FromResult(new PaymentResult 
        { 
            Success = true, 
            TransactionId = "dummy_txn_" + Guid.NewGuid().ToString("N")
        });
    }

    public Task<bool> RefundPaymentAsync(string transactionId)
    {
        // Simulate refund
        return Task.FromResult(true);
    }
}
