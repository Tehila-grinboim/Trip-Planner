using System.ComponentModel.DataAnnotations;
namespace TripPlannerApi.DTOs
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(50)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public required string FullName { get; set; }

        [Required]
        [MinLength(4)]
        public required string Password { get; set; }
    }
}
