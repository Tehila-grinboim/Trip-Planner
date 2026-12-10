using System.ComponentModel.DataAnnotations;

namespace TripPlannerApi.DTOs
{
    public class UpdateTripDto
    {
        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Destination { get; set; }

        [Required]
        public required DateTime Date { get; set; }

        [Range(0.01, 100000, ErrorMessage = "המחיר חייב להיות בין 0.01 ל-100,000")]
        public required decimal Price { get; set; }

        [Range(1, 1000, ErrorMessage = "מספר המקומות חייב להיות בין 1 ל-1000")]
        public required int MaxPeople { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; } = "";

        [MaxLength(300)]
        public string ImageUrl { get; set; } = "";
    }
}
