namespace RideMatchingSystem.Model
{
    public class RiderRequest
    {
        public long Id { get; set; }
        public long RiderId { get; set; }
        public long? DriverId { get; set; }
        public double PickupLatitude { get; set; }
        public double PickupLongitude { get; set; }
        public string? Status { get; set; }
        public Rider? Rider { get; set; }
        public Driver? Driver { get; set; }
    }
}
