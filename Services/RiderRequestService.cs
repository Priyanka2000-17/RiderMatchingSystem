using Microsoft.EntityFrameworkCore;
using RideMatchingSystem.Data;
using RideMatchingSystem.DTOs;
using RideMatchingSystem.Model;
using static RideMatchingSystem.Model.RideStatusEnum;

namespace RideMatchingSystem.Services;

public class RiderRequestService
{
    private readonly AppDbContext _context;

    public RiderRequestService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<long> CreateRideRequestAsync(
        CreateRideRequestDto dto)
    {
        using var transaction =
            await _context.Database.BeginTransactionAsync();

        var rideRequest = new RiderRequest
        {
            RiderId = dto.Id,

            PickupLatitude = dto.PickupLatitude,

            PickupLongitude = dto.PickupLongitude,

            Status = RideStatus.Searching.ToString(),
        };

        var nearestDriver = await _context.TblDrivers
            .Where(x => x.IsOnline && x.IsAvailable)
            .OrderBy(x =>
                Math.Sqrt(
                    Math.Pow(
                        x.Latitude - dto.PickupLatitude,
                        2)
                    +
                    Math.Pow(
                        x.Longitude - dto.PickupLongitude,
                        2)))
            .FirstOrDefaultAsync();

        if (nearestDriver != null)
        {
            nearestDriver.IsAvailable = false;

            rideRequest.DriverId = nearestDriver.Id;

            rideRequest.Status = RideStatus.Accept.ToString();
        }
        else
        {
            rideRequest.Status =
                RideStatus.NoDriverFound.ToString();
        }

        _context.TblRiderRequests.Add(rideRequest);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return rideRequest.Id;
    }

    public async Task<RiderRequest?> GetRideRequestAsync(
        long rideRequestId)
    {
        return await _context.TblRiderRequests
            .Include(x => x.Driver)
            .Include(x => x.Rider)
            .FirstOrDefaultAsync(
                x => x.Id == rideRequestId);
    }

    public async Task<bool> UpdateRideStatusAsync(
        long rideRequestId,
        RideStatus status)
    {
        var rideRequest = await _context.TblRiderRequests
            .FirstOrDefaultAsync(
                x => x.Id == rideRequestId);

        if (rideRequest == null)
            return false;

        rideRequest.Status = status.ToString();

        if (status == RideStatus.Complete ||
            status == RideStatus.Cancel)
        {
            if (rideRequest.DriverId.HasValue)
            {
                var driver = await _context.TblDrivers
                    .FirstOrDefaultAsync(
                        x => x.Id ==
                        rideRequest.DriverId.Value);

                if (driver != null)
                {
                    driver.IsAvailable = true;
                }
            }
        }

        await _context.SaveChangesAsync();

        return true;
    }
}