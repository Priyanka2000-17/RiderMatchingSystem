using Microsoft.AspNetCore.Mvc;
using RideMatchingSystem.Model;
using RideMatchingSystem.Services;

namespace RideMatchingSystem.Controllers;

[ApiController]
[Route("api/riders")]
public class RidersController : ControllerBase
{
    private readonly RiderService _riderService;

    public RidersController(
        RiderService riderService)
    {
        _riderService = riderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRider(
        Rider rider)
    {
        var result =
            await _riderService.CreateRiderAsync(rider);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRiders()
    {
        var riders =
            await _riderService.GetAllRidersAsync();

        return Ok(riders);
    }

    [HttpGet("{riderId}")]
    public async Task<IActionResult> GetRider(
        long riderId)
    {
        var rider =
            await _riderService.GetRiderAsync(riderId);

        if (rider == null)
            return NotFound();

        return Ok(rider);
    }
}