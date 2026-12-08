using static TripPlannerApi.Models.Enums;

namespace TripPlannerApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string FullName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public UserRole Role { get; set; } = UserRole.User;

        public List<Booking> Bookings { get; set; } = new();
    }
}
