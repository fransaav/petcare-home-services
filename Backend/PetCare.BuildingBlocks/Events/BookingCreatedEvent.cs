using System;

namespace PetCare.BuildingBlocks.Events;

public class BookingCreatedEvent : IEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;

    public int BookingId { get; set; }
    public int PetId { get; set; }
    public string ServiceType { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
