using System;

namespace PetCare.BuildingBlocks.Events;

public interface IEvent
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}
