using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCare.Api.DTOs;
using PetCare.Modules.Identity.Domain;
using PetCare.Modules.Pets.Domain;
using PetCare.Modules.Providers.Domain;
using PetCare.Modules.Services.Domain;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Billing.Domain;
using PetCare.Modules.Promotions.Domain;
using PetCare.Core.Interfaces;
using PetCare.Infrastructure.Data;

namespace PetCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly PetCareDbContext _context;
    private readonly IPaymentGatewayService _paymentService;

    public PaymentsController(PetCareDbContext context, IPaymentGatewayService paymentService)
    {
        _context = context;
        _paymentService = paymentService;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponseDto>> ProcessPayment(CreatePaymentDto dto)
    {
        // 1. Check if booking exists
        var booking = await _context.ServiceBookings.FindAsync(dto.ServiceBookingId);
        if (booking == null) return NotFound("Booking not found");

        var isEfectivo = dto.PaymentMethodId.Equals("Efectivo", StringComparison.OrdinalIgnoreCase);

        PaymentResult? result = null;
        if (!isEfectivo)
        {
            // 2. Call the payment gateway service for non-cash
            result = await _paymentService.ProcessPaymentAsync(dto.Amount, dto.Currency, dto.PaymentMethodId);
        }

        // 3. Record the payment attempt in our DB
        var payment = new Payment
        {
            ServiceBookingId = dto.ServiceBookingId,
            Amount = dto.Amount,
            Date = DateTime.UtcNow,
            Status = isEfectivo ? "Pending" : (result!.Success ? "Succeeded" : "Failed"),
            GatewayTransactionId = isEfectivo ? null : result?.TransactionId
        };

        _context.Payments.Add(payment);
        
        // 4. Optionally update booking status
        if (!isEfectivo && result != null && result.Success && booking.Status == BookingStatus.Pending)
        {
            booking.Status = BookingStatus.Confirmed;
        }

        await _context.SaveChangesAsync();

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
        var payment = await _context.Payments.FirstOrDefaultAsync(p => p.ServiceBookingId == bookingId && p.Status == "Pending");
        if (payment == null)
        {
            return NotFound(new { Message = "No pending payment found for this booking" });
        }

        payment.Status = "Succeeded";
        
        var booking = await _context.ServiceBookings.FindAsync(bookingId);
        if (booking != null && booking.Status == BookingStatus.Pending)
        {
            booking.Status = BookingStatus.Confirmed;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }
}

