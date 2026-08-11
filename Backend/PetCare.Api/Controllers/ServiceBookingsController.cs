using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MediatR;
using PetCare.Modules.Booking.Application.DTOs;
using PetCare.Modules.Booking.Application.Commands;
using PetCare.Modules.Booking.Application.Queries;

namespace PetCare.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ServiceBookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ServiceBookingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceBookingResponseDto>>> GetServiceBookings()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        bool isProvider = User.IsInRole("Proveedor");

        var query = new GetServiceBookingsQuery
        {
            CurrentUserId = currentUserId ?? string.Empty,
            IsProvider = isProvider
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceBookingResponseDto>> GetServiceBooking(int id)
    {
        var query = new GetServiceBookingByIdQuery { Id = id };
        var result = await _mediator.Send(query);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceBookingResponseDto>> CreateServiceBooking(CreateServiceBookingCommand command)
    {
        command.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        var result = await _mediator.Send(command);

        return CreatedAtAction(nameof(GetServiceBooking), new { id = result.Id }, result);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateServiceBookingStatus(int id, UpdateServiceBookingStatusCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        var result = await _mediator.Send(command);

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteServiceBooking(int id)
    {
        var command = new DeleteServiceBookingCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}
