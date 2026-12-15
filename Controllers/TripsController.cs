using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlannerApi.Data;
using TripPlannerApi.DTOs;
using TripPlannerApi.Models;
using static TripPlannerApi.Models.Enums;

namespace TripPlannerApi.Controllers
{
    [ApiController]
    [Route("trips")]
    public class TripsController(TripContext context) : ControllerBase
    {
        // GET /trips?destination=צפון&sortBy=price&sortDir=desc&page=1&pageSize=10 - רשימת טיולים עם סינון, מיון ועימוד
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TripPageDto>> GetAll([FromQuery] TripQueryDto q)
        {
            // חוק עסק: ערכי עימוד לא תקינים
            if (q.Page < 1)
                return BadRequest("page חייב להיות 1 או יותר");
            if (q.PageSize < 1)
                return BadRequest("pageSize חייב להיות 1 או יותר");
            if (q.PageSize > 50)
                q.PageSize = 50;

            // חוק עסק: טווח מחירים לא הגיוני
            if (q.MinPrice.HasValue && q.MaxPrice.HasValue && q.MinPrice > q.MaxPrice)
                return BadRequest("מחיר מינימום לא יכול להיות גדול ממחיר מקסימום");

            // 1. בונים את השאילתה - עדיין לא נשלח כלום למסד
            IQueryable<Trip> query = context.Trips.AsNoTracking();

            // 2. מוסיפים תנאי רק אם הלקוח שלח אותו
            if (!string.IsNullOrWhiteSpace(q.Destination))
                query = query.Where(t => t.Destination.Contains(q.Destination));
            if (q.MinPrice.HasValue)
                query = query.Where(t => t.Price >= q.MinPrice.Value);
            if (q.MaxPrice.HasValue)
                query = query.Where(t => t.Price <= q.MaxPrice.Value);
            if (q.FromDate.HasValue)
                query = query.Where(t => t.Date >= q.FromDate.Value);
            if (q.ToDate.HasValue)
                query = query.Where(t => t.Date <= q.ToDate.Value);
            if (q.BookedByUserId.HasValue)
                query = query.Where(t => t.Bookings.Any(b =>
                    b.UserId == q.BookedByUserId.Value && b.Status == BookingStatus.Active));

            // 3. ספירה - כמה טיולים עברו את הסינון, לפני שחותכים לעמודים
            int totalCount = await query.CountAsync();

            // 4. מיון - ברירת מחדל: לפי תאריך, בסדר עולה. ThenBy(Id) כדי שהסדר יהיה יציב
            bool desc = q.SortDir?.ToLower() == "desc";

            if (q.SortBy?.ToLower() == "price")
                query = desc ? query.OrderByDescending(t => t.Price).ThenBy(t => t.Id)
                             : query.OrderBy(t => t.Price).ThenBy(t => t.Id);
            else
                query = desc ? query.OrderByDescending(t => t.Date).ThenBy(t => t.Id)
                             : query.OrderBy(t => t.Date).ThenBy(t => t.Id);

            // 5. עימוד - מדלגים על העמודים הקודמים ולוקחים עמוד אחד
            var trips = await query
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(t => new TripDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Destination = t.Destination,
                    Date = t.Date,
                    Price = t.Price,
                    MaxPeople = t.MaxPeople,
                    Description = t.Description,
                    ImageUrl = t.ImageUrl,
                    RegisteredCount = t.Bookings
                        .Where(b => b.Status == BookingStatus.Active)
                        .Sum(b => b.People),
                    Tags = t.Tags.Select(g => g.Name).ToList()
                })
                .ToListAsync();

            return Ok(new TripPageDto
            {
                Items = trips,
                TotalCount = totalCount,
                Page = q.Page,
                PageSize = q.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)q.PageSize)
            });
        }

        // GET /trips/available - טיולים עתידיים שעדיין יש בהם מקום
        [HttpGet("available")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TripDto>>> GetAvailable()
        {
            var trips = await context.Trips
                .AsNoTracking()
                .Where(t => t.Date >= DateTime.Today &&
                            t.MaxPeople - t.Bookings
                                .Where(b => b.Status == BookingStatus.Active)
                                .Sum(b => b.People) > 0)
                .OrderBy(t => t.Date)
                .Select(t => new TripDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Destination = t.Destination,
                    Date = t.Date,
                    Price = t.Price,
                    MaxPeople = t.MaxPeople,
                    Description = t.Description,
                    ImageUrl = t.ImageUrl,
                    RegisteredCount = t.Bookings
                        .Where(b => b.Status == BookingStatus.Active)
                        .Sum(b => b.People),
                    Tags = t.Tags.Select(g => g.Name).ToList()
                })
                .ToListAsync();

            return Ok(trips);
        }


        // GET /trips/5 - טיול בודד כולל כמות נרשמים
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripDto>> GetById(int id)
        {
            var trip = await context.Trips
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TripDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Destination = t.Destination,
                    Date = t.Date,
                    Price = t.Price,
                    MaxPeople = t.MaxPeople,
                    Description = t.Description,
                    ImageUrl = t.ImageUrl,
                    RegisteredCount = t.Bookings
                        .Where(b => b.Status == BookingStatus.Active)
                        .Sum(b => b.People),
                    Tags = t.Tags.Select(g => g.Name).ToList()
                })
                .FirstOrDefaultAsync();

            // חוק עסק: טיול לא קיים
            if (trip == null)
                return NotFound("הטיול לא נמצא");

            return Ok(trip);
        }

        // POST /trips?userId=1 - הוספת טיול (אדמינית בלבד)
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TripDto>> Create([FromQuery] int userId, [FromBody] CreateTripDto dto)
        {
            // 1. בדיקת הרשאת אדמינית
            if (!await IsAdmin(userId))
                return StatusCode(403, "רק אדמינית יכולה להוסיף טיול");

            // 2. תאריך שכבר עבר
            if (dto.Date.Date < DateTime.Today)
                return BadRequest("אי אפשר להוסיף טיול בתאריך שכבר עבר");

            // הכול תקין - יוצרים טיול
            var trip = new Trip
            {
                Name = dto.Name,
                Destination = dto.Destination,
                Date = dto.Date,
                Price = dto.Price,
                MaxPeople = dto.MaxPeople,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl
            };

            context.Trips.Add(trip);
            await context.SaveChangesAsync();

            return StatusCode(201, new TripDto
            {
                Id = trip.Id,
                Name = trip.Name,
                Destination = trip.Destination,
                Date = trip.Date,
                Price = trip.Price,
                MaxPeople = trip.MaxPeople,
                Description = trip.Description,
                ImageUrl = trip.ImageUrl
            });
        }

        // PUT /trips/5?userId=1 - עדכון טיול (אדמינית בלבד)
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int id, [FromQuery] int userId, [FromBody] UpdateTripDto dto)
        {
            // 1. בדיקת הרשאת אדמינית
            if (!await IsAdmin(userId))
                return StatusCode(403, "רק אדמינית יכולה לעדכן טיול");

            // 2. הטיול קיים?
            var trip = await context.Trips.FindAsync(id);
            if (trip == null)
                return NotFound("הטיול לא נמצא");

            // 3. חוק עסק: אי אפשר לערוך טיול שיש לו נרשמים
            if (await HasRegistrations(id))
                return Conflict("אי אפשר לעדכן טיול שיש לו נרשמים");

            // 4. תאריך שכבר עבר
            if (dto.Date.Date < DateTime.Today)
                return BadRequest("אי אפשר לקבוע טיול לתאריך שכבר עבר");

            trip.Name = dto.Name;
            trip.Destination = dto.Destination;
            trip.Date = dto.Date;
            trip.Price = dto.Price;
            trip.MaxPeople = dto.MaxPeople;
            trip.Description = dto.Description;
            trip.ImageUrl = dto.ImageUrl;

            await context.SaveChangesAsync();
            return NoContent();
        }
        // DELETE /trips/5?userId=1 - מחיקת טיול (אדמינית בלבד)
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id, [FromQuery] int userId)
        {
            // 1. בדיקת הרשאת אדמינית
            if (!await IsAdmin(userId))
                return StatusCode(403, "רק אדמינית יכולה למחוק טיול");

            // 2. הטיול קיים?
            var trip = await context.Trips.FindAsync(id);
            if (trip == null)
                return NotFound("הטיול לא נמצא");

            // 3. חוק עסק: אי אפשר למחוק טיול שיש לו נרשמים
            if (await HasRegistrations(id))
                return Conflict("אי אפשר למחוק טיול שיש לו נרשמים");

            // טרנזקציה: מוחקים את ההזמנות המבוטלות ואת הטיול כיחידה אחת
            using var transaction = await context.Database.BeginTransactionAsync();

            // 4. ההזמנות המבוטלות של הטיול (טבלת Bookings)
            var cancelled = await context.Bookings
                .Where(b => b.TripId == id && b.Status == BookingStatus.Cancelled)
                .ToListAsync();
            context.Bookings.RemoveRange(cancelled);

            // 5. הטיול עצמו (טבלת Trips). הקישורים לתגיות (TagTrip) נמחקים אוטומטית
            context.Trips.Remove(trip);

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            return NoContent();
        }
        // POST /trips/5/tags/2?userId=1 - הוספת תגית לטיול
        [HttpPost("{id}/tags/{tagId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddTag(int id, int tagId, [FromQuery] int userId)
        {
            // 1. בדיקת הרשאת אדמינית
            if (!await IsAdmin(userId))
                return StatusCode(403, "רק אדמינית יכולה לשנות תגיות");

            // 2. הטיול קיים?
            var trip = await context.Trips.Include(t => t.Tags).FirstOrDefaultAsync(t => t.Id == id);
            if (trip == null)
                return NotFound("הטיול לא נמצא");

            // 3. התגית קיימת?
            var tag = await context.Tags.FindAsync(tagId);
            if (tag == null)
                return NotFound("התגית לא נמצאה");

            // 4. התגית כבר משויכת?
            if (trip.Tags.Any(g => g.Id == tagId))
                return Conflict("התגית כבר משויכת לטיול");

            trip.Tags.Add(tag);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /trips/5/tags/2?userId=1 - הסרת תגית מטיול
        [HttpDelete("{id}/tags/{tagId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveTag(int id, int tagId, [FromQuery] int userId)
        {
            // 1. בדיקת הרשאת אדמינית
            if (!await IsAdmin(userId))
                return StatusCode(403, "רק אדמינית יכולה לשנות תגיות");

            // 2. הטיול קיים?
            var trip = await context.Trips.Include(t => t.Tags).FirstOrDefaultAsync(t => t.Id == id);
            if (trip == null)
                return NotFound("הטיול לא נמצא");

            // 3. התגית משויכת לטיול?
            var tag = trip.Tags.FirstOrDefault(g => g.Id == tagId);
            if (tag == null)
                return NotFound("התגית לא משויכת לטיול הזה");

            trip.Tags.Remove(tag);
            await context.SaveChangesAsync();
            return NoContent(); 
        }

        // פונקציות עזר

        // בדיקה אם המשתמש הוא אדמין
        private async Task<bool> IsAdmin(int userId)
        {
            return await context.Users.AnyAsync(u => u.Id == userId && u.Role == UserRole.Admin);
        }

        // בדיקה אם יש לטיול הזמנות פעילות
        private async Task<bool> HasRegistrations(int tripId)
        {
            return await context.Bookings.AnyAsync(b => b.TripId == tripId && b.Status == BookingStatus.Active);
        }
    }
}
