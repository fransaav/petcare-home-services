using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCare.Api.DTOs;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Billing.Domain;
using PetCare.BuildingBlocks.Enums;
using PetCare.Core.Interfaces;
using PetCare.Modules.Billing.Infrastructure;
using PetCare.Modules.Booking.Infrastructure;

namespace PetCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly BillingModuleDbContext _billingContext;
    private readonly BookingModuleDbContext _bookingContext;
    private readonly IPaymentGatewayService _paymentService;

    public PaymentsController(BillingModuleDbContext billingContext, BookingModuleDbContext bookingContext, IPaymentGatewayService paymentService)
    {
        _billingContext = billingContext;
        _bookingContext = bookingContext;
        _paymentService = paymentService;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponseDto>> ProcessPayment(CreatePaymentDto dto)
    {
        var booking = await _bookingContext.ServiceBookings.FindAsync(dto.ServiceBookingId);
        if (booking == null) return NotFound("Booking not found");

        var isEfectivo = dto.PaymentMethodId.Equals("Efectivo", StringComparison.OrdinalIgnoreCase);

        PaymentResult? result = null;
        if (!isEfectivo)
        {
            result = await _paymentService.ProcessPaymentAsync(dto.Amount, dto.Currency, dto.PaymentMethodId);
        }

        var payment = new Payment
        {
            ServiceBookingId = dto.ServiceBookingId,
            Amount = dto.Amount,
            Date = DateTime.UtcNow,
            Status = isEfectivo ? "Pending" : (result!.Success ? "Succeeded" : "Failed"),
            GatewayTransactionId = isEfectivo ? null : result?.TransactionId
        };

        _billingContext.Payments.Add(payment);
        
        if (!isEfectivo && result != null && result.Success && booking.Status == BookingStatus.Pending)
        {
            booking.Status = BookingStatus.Confirmed;
            await _bookingContext.SaveChangesAsync();
        }

        await _billingContext.SaveChangesAsync();

        if (!isEfectivo && result != null && !result.Success)
        {
            return BadRequest(new { Message = "Payment failed", Details = result.ErrorMessage });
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
        
        var booking = await _bookingContext.ServiceBookings.FindAsync(bookingId);
        if (booking != null && booking.Status == BookingStatus.Pending)
        {
            booking.Status = BookingStatus.Confirmed;
            await _bookingContext.SaveChangesAsync();
        }

        return NoContent();
    }
}
