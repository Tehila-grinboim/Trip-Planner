using static TripPlannerApi.Models.Enums;

namespace TripPlannerApi.Models
{
    public class Trip
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Destination { get; set; } = "";
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
        public int MaxPeople { get; set; }
        public string Description { get; set; } = "";
        public string ImageUrl { get; set; } = "";

        public List<Booking> Bookings { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();

        public bool IsPast => Date < DateTime.Today;

        public int AvailableSeats => MaxPeople - Bookings
            .Where(b => b.Status == BookingStatus.Active)
            .Sum(b => b.People);
    }
}