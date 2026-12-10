namespace TripPlannerApi.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int People { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "";

        // פרטי הטיול
        public int TripId { get; set; }
        public string TripName { get; set; } = "";
        public string Destination { get; set; } = "";
        public DateTime TripDate { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = "";

        // מאפיינים מחושבים
        public decimal TotalPrice => Price * People;

        public bool CanCancel => Status == "Active" && TripDate >= DateTime.Today.AddDays(3);
    }

}