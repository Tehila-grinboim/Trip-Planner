using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlannerApi.Data;
using TripPlannerApi.DTOs;
using TripPlannerApi.Models;
using static TripPlannerApi.Models.Enums;
using System.Data;

namespace TripPlannerApi.Controllers
{
    [ApiController]
    [Route("bookings")]
    public class BookingsController(TripContext context) : ControllerBase
    {
        // GET /bookings?userId=2 - ההזמנות של משתמשת
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<BookingDto>>> GetByUser([FromQuery] int userId)
        {
            // חוק עסק: משתמשת לא קיימת
            bool userExists = await context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
                return NotFound("המשתמשת לא נמצאה");

            var bookings = await context.Bookings
                .AsNoTracking()
                .Where(b => b.UserId == userId && b.Status == BookingStatus.Active)
                .OrderBy(b => b.Trip!.Date)
                .Select(b => new BookingDto
                {
                    Id = b.Id,
                    People = b.People,
                    CreatedAt = b.CreatedAt,
                    Status = b.Status.ToString(),
                    TripId = b.TripId,
                    TripName = b.Trip!.Name,
                    Destination = b.Trip.Destination,
                    TripDate = b.Trip.Date,
                    Price = b.Trip.Price,
                    ImageUrl = b.Trip.ImageUrl
                })
                .ToListAsync();

            return Ok(bookings);
        }

        // POST /bookings - הרשמה לטיול
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BookingDto>> Create([FromBody] CreateBookingDto dto)
        {
            // פותחים טרנזקציה - כל הבדיקות והשמירה כיחידה אחת
            using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            // 1. המשתמשת קיימת?
            bool userExists = await context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                return NotFound("המשתמשת לא נמצאה");

            // 2. הטיול קיים?
            var trip = await context.Trips.FindAsync(dto.TripId);
            if (trip == null)
                return NotFound("הטיול לא נמצא");

            // 3. הטיול כבר עבר?
            if (trip.IsPast)
                return BadRequest("הטיול כבר התקיים");

            // 4. תאריך אחרון להרשמה - עד יומיים לפני הטיול
            if (trip.Date < DateTime.Today.AddDays(2))
                return BadRequest("ההרשמה לטיול נסגרה (עד יומיים לפני הטיול)");

            // 5. כבר רשומה לטיול הזה?
            bool alreadyBooked = await context.Bookings.AnyAsync(b =>
                b.UserId == dto.UserId &&
                b.TripId == dto.TripId &&
                b.Status == BookingStatus.Active);
            if (alreadyBooked)
                return Conflict("את כבר רשומה לטיול הזה");

            // 6. יש מספיק מקומות?
            int taken = await context.Bookings
                .Where(b => b.TripId == dto.TripId && b.Status == BookingStatus.Active)
                .SumAsync(b => b.People);

            if (taken + dto.People > trip.MaxPeople)
                return Conflict($"אין מספיק מקומות. נשארו {trip.MaxPeople - taken} מקומות");

            // הכול תקין - יוצרים הזמנה
            var booking = new Booking
            {
                UserId = dto.UserId,
                TripId = dto.TripId,
                People = dto.People,
                CreatedAt = DateTime.Now,
                Status = BookingStatus.Active
            };

            context.Bookings.Add(booking);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            return StatusCode(201, new BookingDto
            {
                Id = booking.Id,
                People = booking.People,
                CreatedAt = booking.CreatedAt,
                Status = booking.Status.ToString(),
                TripId = trip.Id,
                TripName = trip.Name,
                Destination = trip.Destination,
                TripDate = trip.Date,
                Price = trip.Price,
                ImageUrl = trip.ImageUrl
            });
        }
        // DELETE /bookings/5 - ביטול הרשמה
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await context.Bookings
                .Include(b => b.Trip)
                .FirstOrDefaultAsync(b => b.Id == id);

            // הזמנה לא קיימת
            if (booking == null)
                return NotFound("ההזמנה לא נמצאה");

            // כבר בוטלה
            if (booking.Status == BookingStatus.Cancelled)
                return BadRequest("ההזמנה כבר בוטלה");

            // ביטול רק עד 3 ימים לפני הטיול
            if (booking.Trip!.Date < DateTime.Today.AddDays(3))
                return BadRequest("אפשר לבטל רק עד 3 ימים לפני הטיול");

            booking.Status = BookingStatus.Cancelled;
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}