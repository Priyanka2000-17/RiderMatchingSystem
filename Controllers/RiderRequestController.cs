using Microsoft.AspNetCore.Mvc;
using RideMatchingSystem.DTOs;
using RideMatchingSystem.Services;
using static RideMatchingSystem.Model.RideStatusEnum;

namespace RideMatchingSystem.Controllers;

[ApiController]
[Route("api/riderequests")]
public class RideRequestsController : ControllerBase
{
    private readonly RiderRequestService _riderRequestService;

    public RideRequestsController(
        RiderRequestService riderRequestService)
    {
        _riderRequestService = riderRequestService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRideRequest(
        CreateRideRequestDto dto)
    {
        var riderRequestId =
            await _riderRequestService
                .CreateRideRequestAsync(dto);

        return Ok(riderRequestId);
    }

    [HttpGet("{rideRequestId}")]
    public async Task<IActionResult> GetRideRequest(
        long riderRequestId)
    {
        var rideRequest =
            await _riderRequestService
                .GetRideRequestAsync(riderRequestId);

        if (rideRequest == null)
            return NotFound();

        return Ok(rideRequest);
    }

    [HttpPut("{rideRequestId}/status")]
    public async Task<IActionResult> UpdateStatus(
        long riderRequestId,
        [FromQuery] RideStatus status)
    {
        var result =
            await _riderRequestService
                .UpdateRideStatusAsync(
                    riderRequestId,
                    status);

        if (!result)
            return NotFound();

        return Ok("Ride Status Updated");
    }
}