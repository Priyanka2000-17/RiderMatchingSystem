namespace RideMatchingSystem.Model
{
    public class Driver
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsOnline { get; set; }
        public bool IsAvailable { get; set; }
    }
}
