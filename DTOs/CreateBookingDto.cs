using System.ComponentModel.DataAnnotations;

namespace TripPlannerApi.DTOs
{
    public class CreateBookingDto
    {
        [Required]
        public required int UserId { get; set; }

        [Required]
        public required int TripId { get; set; }

        [Range(1, 10, ErrorMessage = "כמות האנשים חייבת להיות בין 1 ל-10")]
        public required int People { get; set; }
    }
}