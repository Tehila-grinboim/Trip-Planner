namespace TripPlannerApi.DTOs
{
    public class TripPageDto
    {
        public List<TripDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}
