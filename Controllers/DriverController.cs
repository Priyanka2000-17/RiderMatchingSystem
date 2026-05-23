using Microsoft.AspNetCore.Mvc;
using RideMatchingSystem.DTOs;
using RideMatchingSystem.Services;

namespace RideMatchingSystem.Controllers;

[ApiController]
[Route("api/drivers")]
public class DriversController : ControllerBase
{
    private readonly DriverService _driverService;

    public DriversController(
        DriverService driverService)
    {
        _driverService = driverService;
    }

    [HttpPost("{driverId}/online")]
    public async Task<IActionResult> GoOnline(
        long driverId)
    {
        await _driverService.GoOnlineAsync(driverId);

        return Ok("Driver Online");
    }

    [HttpPost("{driverId}/location")]
    public async Task<IActionResult> UpdateLocation(
        long driverId,
        UpdateDriverLocationDto dto)
    {
        await _driverService.UpdateLocationAsync(
            driverId,
            dto);

        return Ok("Location Updated");
    }
}