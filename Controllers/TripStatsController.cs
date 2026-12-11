using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlannerApi.Data;
using TripPlannerApi.DTOs;
using static TripPlannerApi.Models.Enums;

namespace TripPlannerApi.Controllers
{
    [ApiController]
    [Route("stats")]
    public class TripStatsController(TripContext context) : ControllerBase
    {
        // GET /stats/destinations - כמות נרשמים לכל יעד
        [HttpGet("destinations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DestinationStatDto>>> GetDestinations()
        {
            //ToQueryString - מאפשר לנו לראות את ה-SQL שנוצר ע"י EF Core
            // 1. בונים את השאילתה - עדיין לא נשלח כלום למסד
            var query = context.Bookings
                .AsNoTracking()
                .Where(b => b.Status == BookingStatus.Active)
                .GroupBy(b => b.Trip!.Destination)
                .Select(g => new DestinationStatDto
                {
                    Destination = g.Key,
                    TotalPeople = g.Sum(b => b.People)
                })
                .OrderByDescending(s => s.TotalPeople);

            // 2. הדפסת ה-SQL שנוצר - לפני שהוא נשלח למסד
            Console.WriteLine(query.ToQueryString());

            // 3. רק עכשיו שולחים למסד
            var stats = await query.ToListAsync();

            return Ok(stats);
        }

        // GET /stats/top-trips?n=5 - הטיולים הפופולריים ביותר
        [HttpGet("top-trips")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<TopTripDto>>> GetTopTrips([FromQuery] int n = 5)
        {
            // חוק עסק: n בטווח הגיוני
            if (n < 1 || n > 50)
                return BadRequest("n חייב להיות בין 1 ל-50");

            var top = await context.Trips
                .AsNoTracking()
                .Select(t => new TopTripDto
                {
                    TripId = t.Id,
                    Name = t.Name,
                    Destination = t.Destination,
                    RegisteredCount = t.Bookings
                        .Where(b => b.Status == BookingStatus.Active)
                        .Sum(b => b.People)
                })
                .OrderByDescending(t => t.RegisteredCount)
                .ThenBy(t => t.TripId)
                .Take(n)
                .ToListAsync();

            return Ok(top);
        }
    }
}
