using System.Threading.Tasks;
using MassTransit;
using PetCare.BuildingBlocks.Commands;
using PetCare.BuildingBlocks.Events;

namespace PetCare.Modules.Providers.Application.Consumers;

public class ReserveProviderSlotCommandConsumer : IConsumer<ReserveProviderSlotCommand>
{
    public async Task Consume(ConsumeContext<ReserveProviderSlotCommand> context)
    {
        var command = context.Message;
        
        // Simular verificación de disponibilidad del proveedor
        await Task.Delay(100);
        
        // Asumimos éxito por defecto.
        // Para simular un fallo y probar la compensación, podríamos hacer:
        // if (command.Date.DayOfWeek == System.DayOfWeek.Sunday) { fallar }
        
        await context.Publish(new ProviderSlotReservedEvent(command.CorrelationId));
    }
}
