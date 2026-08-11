using System;

namespace PetCare.BuildingBlocks.Commands;

public record ReserveProviderSlotCommand(Guid CorrelationId, Guid ProviderId, DateTime Date) : ICommand
{
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
