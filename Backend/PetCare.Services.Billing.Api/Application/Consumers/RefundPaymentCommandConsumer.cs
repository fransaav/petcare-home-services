using System.Threading.Tasks;
using MassTransit;
using PetCare.BuildingBlocks.Commands;

namespace PetCare.Modules.Billing.Application.Consumers;

public class RefundPaymentCommandConsumer : IConsumer<RefundPaymentCommand>
{
    public async Task Consume(ConsumeContext<RefundPaymentCommand> context)
    {
        var command = context.Message;
        
        // Simular reembolso de pago
        await Task.Delay(100); 
        
        // Aquí no necesitamos publicar un evento a menos que la saga lo escuche,
        // pero la saga asume Cancelled tras enviar este comando.
    }
}
