namespace TripPlannerApi.DTOs
{
    public class TripDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Destination { get; set; } = "";
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
        public int MaxPeople { get; set; }
        public string Description { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public int RegisteredCount { get; set; }
        public List<string> Tags { get; set; } = new();
    }
}
