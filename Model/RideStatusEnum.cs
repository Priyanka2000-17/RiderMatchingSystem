namespace RideMatchingSystem.Model
{
    public class RideStatusEnum
    {
        public enum RideStatus
        {
            Searching,

            Accept,

            DriverArriving,

            RideStarted,

            Complete,

            Cancel,

            NoDriverFound
        }
    }
}
