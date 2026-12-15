namespace TripPlannerApi.DTOs
{
    public class TripQueryDto
    {
        public string? Destination { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? BookedByUserId { get; set; }

        public string? SortBy { get; set; }
        public string? SortDir { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
