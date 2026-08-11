using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCare.Api.DTOs;
using PetCare.Modules.Billing.Domain;
using PetCare.Modules.Billing.Infrastructure;
using MassTransit;
using PetCare.BuildingBlocks.Events;

namespace PetCare.Services.Billing.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly BillingModuleDbContext _billingContext;
    private readonly IPublishEndpoint _publishEndpoint;

    public PaymentsController(BillingModuleDbContext billingContext, IPublishEndpoint publishEndpoint)
    {
        _billingContext = billingContext;
        _publishEndpoint = publishEndpoint;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponseDto>> ProcessPayment(CreatePaymentDto dto)
    {
        var isEfectivo = dto.PaymentMethodId.Equals("Efectivo", StringComparison.OrdinalIgnoreCase);

        var payment = new Payment
        {
            ServiceBookingId = dto.ServiceBookingId,
            Amount = dto.Amount,
            Date = DateTime.UtcNow,
            Status = isEfectivo ? "Pending" : "Succeeded",
            GatewayTransactionId = isEfectivo ? null : Guid.NewGuid().ToString() // Mock transaction ID
        };

        _billingContext.Payments.Add(payment);
        await _billingContext.SaveChangesAsync();

        if (!isEfectivo)
        {
            // Simulate that payment succeeded and notify Booking service via event
            // Note: In a real system, you'd use a CorrelationId from the original request or saga
            await _publishEndpoint.Publish(new PaymentProcessedEvent(Guid.NewGuid()));
        }

        var response = new PaymentResponseDto
        {
            Id = payment.Id,
            Amount = payment.Amount,
            Status = payment.Status,
            GatewayTransactionId = payment.GatewayTransactionId,
            ServiceBookingId = payment.ServiceBookingId
        };

        return Ok(response);
    }

    [HttpPatch("confirm/{bookingId}")]
    public async Task<IActionResult> ConfirmPayment(int bookingId)
    {
        var payment = await _billingContext.Payments.FirstOrDefaultAsync(p => p.ServiceBookingId == bookingId && p.Status == "Pending");
        if (payment == null)
        {
            return NotFound(new { Message = "No pending payment found for this booking" });
        }

        payment.Status = "Succeeded";
        await _billingContext.SaveChangesAsync();
        
        await _publishEndpoint.Publish(new PaymentProcessedEvent(Guid.NewGuid()));

        return NoContent();
    }
}

