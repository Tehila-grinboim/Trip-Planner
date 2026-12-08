using static TripPlannerApi.Models.Enums;

namespace TripPlannerApi.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public int TripId { get; set; }
        public Trip? Trip { get; set; }

        public int People { get; set; }
        public DateTime CreatedAt { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Active;
    }
}