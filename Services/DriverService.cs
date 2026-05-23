using Microsoft.EntityFrameworkCore;
using RideMatchingSystem.Data;
using RideMatchingSystem.DTOs;

namespace RideMatchingSystem.Services;

public class DriverService
{
    private readonly AppDbContext _context;

    public DriverService(AppDbContext context)
    {
        _context = context;
    }

    public async Task GoOnlineAsync(long driverId)
    {
        var driver = await _context.TblDrivers
            .FirstOrDefaultAsync(x => x.Id == driverId);

        if (driver == null)
            return;

        driver.IsOnline = true;
        driver.IsAvailable = true;

        await _context.SaveChangesAsync();
    }

    public async Task UpdateLocationAsync(
        long driverId,
        UpdateDriverLocationDto dto)
    {
        var driver = await _context.TblDrivers
            .FirstOrDefaultAsync(x => x.Id == driverId);

        if (driver == null)
            return;

        driver.Latitude = dto.Latitude;
        driver.Longitude = dto.Longitude;

        await _context.SaveChangesAsync();
    }
}