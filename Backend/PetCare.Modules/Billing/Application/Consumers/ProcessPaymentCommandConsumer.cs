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
        
        // Simular procesamiento de pago
        // En un caso real se llamaría a Stripe, PayPal, etc.
        await Task.Delay(100); 
        
        // Asumimos éxito por ahora
        await context.Publish(new PaymentProcessedEvent(command.CorrelationId));
    }
}
