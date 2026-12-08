using System.ComponentModel.DataAnnotations;
namespace TripPlannerApi.DTOs
{
    public class LoginDto
    {
        [Required]
        public required string Name { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
