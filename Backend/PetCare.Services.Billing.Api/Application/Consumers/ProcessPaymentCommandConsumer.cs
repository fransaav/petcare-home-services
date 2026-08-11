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
        
        // Simular un fallo aleatorio (90% de probabilidad) para demostrar la compensación de la Saga
        if (new System.Random().Next(0, 100) < 90)
        {
            await context.Publish(new PaymentFailedEvent(command.CorrelationId, "Simulated Insufficient Funds"));
        }
        else
        {
            await context.Publish(new PaymentProcessedEvent(command.CorrelationId));
        }
    }
}
