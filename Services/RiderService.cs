using Microsoft.EntityFrameworkCore;
using RideMatchingSystem.Data;
using RideMatchingSystem.Model;

namespace RideMatchingSystem.Services;

public class RiderService
{
    private readonly AppDbContext _context;

    public RiderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Rider> CreateRiderAsync(
        Rider rider)
    {
        _context.TblRiders.Add(rider);

        await _context.SaveChangesAsync();

        return rider;
    }

    public async Task<List<Rider>> GetAllRidersAsync()
    {
        return await _context.TblRiders.ToListAsync();
    }

    public async Task<Rider?> GetRiderAsync(long riderId)
    {
        return await _context.TblRiders
            .FirstOrDefaultAsync(x => x.Id == riderId);
    }
}