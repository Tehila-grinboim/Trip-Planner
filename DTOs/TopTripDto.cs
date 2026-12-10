namespace TripPlannerApi.DTOs
{
    public class TopTripDto
    {
        public int TripId { get; set; }
        public string Name { get; set; } = "";
        public string Destination { get; set; } = "";
        public int RegisteredCount { get; set; }
    }
}
