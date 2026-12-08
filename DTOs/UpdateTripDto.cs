using System.ComponentModel.DataAnnotations;

namespace TripPlannerApi.DTOs
    {
        public class UpdateTripDto
        {
            [Required, StringLength(100)]
            public string Name { get; set; } = "";

            [Required, StringLength(100)]
            public string Destination { get; set; } = "";

            public DateTime Date { get; set; }

            [Range(0.01, 100000)]
            public decimal Price { get; set; }

            [Range(1, 1000)]
            public int MaxPeople { get; set; }

            [StringLength(1000)]
            public string Description { get; set; } = "";

            [StringLength(300)]
            public string ImageUrl { get; set; } = "";
        }
    }

