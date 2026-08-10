using System;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.Logging;
using PetCare.BuildingBlocks.Events;

namespace PetCare.Modules.Billing.Application.Consumers;

public class BookingCreatedEventConsumer : IConsumer<BookingCreatedEvent>
{
    private readonly ILogger<BookingCreatedEventConsumer> _logger;

    public BookingCreatedEventConsumer(ILogger<BookingCreatedEventConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<BookingCreatedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("Received BookingCreatedEvent: BookingId={BookingId}, Price={Price}", message.BookingId, message.Price);

        // TODO: In a real scenario, this would create an invoice/payment record in the Billing DB.
        
        return Task.CompletedTask;
    }
}
