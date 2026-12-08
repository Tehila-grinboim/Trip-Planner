namespace TripPlannerApi.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public List<Trip> Trips { get; set; } = new();
    }
}