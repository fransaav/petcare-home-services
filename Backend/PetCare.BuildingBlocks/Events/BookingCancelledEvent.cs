using System;

namespace PetCare.BuildingBlocks.Events;

public record BookingCancelledEvent(int BookingId, Guid CorrelationId) : IEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
