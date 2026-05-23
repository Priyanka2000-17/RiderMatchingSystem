namespace RideMatchingSystem.DTOs
{
    public class CreateRideRequestDto
    {
        public long Id { get; set; }
        public double PickupLatitude { get; set; }
        public double PickupLongitude { get; set; }
    }
}
