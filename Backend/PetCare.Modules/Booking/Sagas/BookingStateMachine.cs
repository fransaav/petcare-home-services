using System;
using MassTransit;
using PetCare.BuildingBlocks.Commands;
using PetCare.BuildingBlocks.Events;

namespace PetCare.Modules.Booking.Sagas;

public class BookingStateMachine : MassTransitStateMachine<BookingState>
{
    public State AwaitingPayment { get; private set; } = null!;
    public State AwaitingProvider { get; private set; } = null!;
    public State Confirmed { get; private set; } = null!;
    public State Cancelled { get; private set; } = null!;

    public Event<BookingCreatedEvent> BookingCreated { get; private set; } = null!;
    public Event<PaymentProcessedEvent> PaymentProcessed { get; private set; } = null!;
    public Event<PaymentFailedEvent> PaymentFailed { get; private set; } = null!;
    public Event<ProviderSlotReservedEvent> ProviderSlotReserved { get; private set; } = null!;
    public Event<ProviderSlotReservationFailedEvent> ProviderSlotReservationFailed { get; private set; } = null!;

    public BookingStateMachine()
    {
        InstanceState(x => x.CurrentState);

        Event(() => BookingCreated, x => x.CorrelateById(context => context.Message.EventId).SelectId(context => context.Message.EventId));
        Event(() => PaymentProcessed, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => PaymentFailed, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => ProviderSlotReserved, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => ProviderSlotReservationFailed, x => x.CorrelateById(context => context.Message.CorrelationId));

        Initially(
            When(BookingCreated)
                .Then(context =>
                {
                    context.Saga.CorrelationId = context.Message.EventId; // EventId used as CorrelationId
                    context.Saga.BookingId = context.Message.BookingId;
                    context.Saga.TotalAmount = context.Message.Price;
                    context.Saga.CreatedAt = DateTime.UtcNow;
                })
                .SendAsync(new Uri("queue:process-payment-queue"), context => context.Init<ProcessPaymentCommand>(new ProcessPaymentCommand(context.Saga.CorrelationId, context.Saga.TotalAmount)))
                .TransitionTo(AwaitingPayment)
        );

        During(AwaitingPayment,
            When(PaymentProcessed)
                .SendAsync(new Uri("queue:reserve-provider-slot-queue"), context => context.Init<ReserveProviderSlotCommand>(new ReserveProviderSlotCommand(context.Saga.CorrelationId, Guid.NewGuid(), DateTime.UtcNow))) 
                .TransitionTo(AwaitingProvider),
            When(PaymentFailed)
                .PublishAsync(context => context.Init<BookingCancelledEvent>(new BookingCancelledEvent(context.Saga.BookingId, context.Saga.CorrelationId)))
                .TransitionTo(Cancelled)
        );

        During(AwaitingProvider,
            When(ProviderSlotReserved)
                .PublishAsync(context => context.Init<BookingConfirmedEvent>(new BookingConfirmedEvent(context.Saga.BookingId, context.Saga.CorrelationId)))
                .TransitionTo(Confirmed),
            When(ProviderSlotReservationFailed)
                .SendAsync(new Uri("queue:refund-payment-queue"), context => context.Init<RefundPaymentCommand>(new RefundPaymentCommand(context.Saga.CorrelationId, context.Saga.TotalAmount)))
                .PublishAsync(context => context.Init<BookingCancelledEvent>(new BookingCancelledEvent(context.Saga.BookingId, context.Saga.CorrelationId)))
                .TransitionTo(Cancelled)
        );
    }
}
