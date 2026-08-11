using System.Threading.Tasks;
using MassTransit;
using PetCare.BuildingBlocks.Commands;
using PetCare.BuildingBlocks.Events;

namespace PetCare.Modules.Billing.Application.Consumers;

public class ProcessPaymentCommandConsumer : IConsumer<ProcessPaymentCommand>
{
    public async Task Consume(ConsumeContext<ProcessPaymentCommand> context)
    {
        var command = context.Message;
        
        // Simulate payment processing (e.g., Stripe, PayPal)
        await Task.Delay(500); // Adding slightly more delay for realism
        
        // Simular un fallo SIEMPRE para demostrar la compensación de la Saga y el rechazo del pago
        await context.Publish(new PaymentFailedEvent(command.CorrelationId, "Simulated Insufficient Funds"));
    }
}
