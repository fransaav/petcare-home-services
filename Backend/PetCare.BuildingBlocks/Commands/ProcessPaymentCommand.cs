using System;

namespace PetCare.BuildingBlocks.Commands;

public record ProcessPaymentCommand(Guid CorrelationId, decimal Amount) : ICommand
{
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
