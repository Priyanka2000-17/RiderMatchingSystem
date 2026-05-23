using Microsoft.EntityFrameworkCore;
using RideMatchingSystem.Model;

namespace RideMatchingSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        { 
        }

        public DbSet<Driver> Drivers { get; set; }

        public DbSet<Rider> TblRiders { get; set; }

        public DbSet<RiderRequest> RidersRequest { get; set; }
    }
}
