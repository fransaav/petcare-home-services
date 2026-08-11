using System;

namespace PetCare.BuildingBlocks.Events;

public record PaymentFailedEvent(Guid CorrelationId, string Reason) : IEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
