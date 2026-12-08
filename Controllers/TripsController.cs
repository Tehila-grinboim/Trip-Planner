using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlannerApi.Data;
using TripPlannerApi.DTOs;
using static TripPlannerApi.Models.Enums;
using TripPlannerApi.Models;

namespace TripPlannerApi.Controllers
{
    [ApiController]
    [Route("trips")]
    public class TripsController(TripContext context) : ControllerBase
    {
        //GET /trips/{id}
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TripDto), StatusCodes.Status200OK)]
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

            if (trip == null)
                return NotFound(new { message = $"טיול עם מזהה {id} לא נמצא" });

            return Ok(trip);
        }


        // POST /trips?userId=1
        [HttpPost]
        [ProducesResponseType(typeof(TripDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TripDto>> Create([FromQuery] int userId, CreateTripDto dto)
        {
            if (!await IsAdmin(userId))
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "רק אדמינית יכולה להוסיף טיול" });

            if (dto.Date.Date < DateTime.Today)
                return BadRequest(new { message = "אי אפשר להוסיף טיול בתאריך שכבר עבר" });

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

            var result = new TripDto
            {
                Id = trip.Id,
                Name = trip.Name,
                Destination = trip.Destination,
                Date = trip.Date,
                Price = trip.Price,
                MaxPeople = trip.MaxPeople,
                Description = trip.Description,
                ImageUrl = trip.ImageUrl
            };

            return CreatedAtAction(nameof(GetById), new { id = trip.Id }, result);
        }



        // PUT /trips/5?userId=1
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int id, [FromQuery] int userId, UpdateTripDto dto)
        {
            if (!await IsAdmin(userId))
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "רק אדמינית יכולה לעדכן טיול" });

            var trip = await context.Trips.FindAsync(id);
            if (trip == null)
                return NotFound(new { message = $"טיול עם מזהה {id} לא נמצא" });

            if (await HasRegistrations(id))
                return Conflict(new { message = "אי אפשר לעדכן טיול שיש לו נרשמים" });

            if (dto.Date.Date < DateTime.Today)
                return BadRequest(new { message = "אי אפשר לקבוע טיול לתאריך שכבר עבר" });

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

        // DELETE /trips/5?userId=1
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id, [FromQuery] int userId)
        {
            if (!await IsAdmin(userId))
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "רק אדמינית יכולה למחוק טיול" });

            var trip = await context.Trips.FindAsync(id);
            if (trip == null)
                return NotFound(new { message = $"טיול עם מזהה {id} לא נמצא" });

            if (await HasRegistrations(id))
                return Conflict(new { message = "אי אפשר למחוק טיול שיש לו נרשמים" });

            context.Trips.Remove(trip);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // POST /trips/5/tags/2?userId=1 - הוספת תגית לטיול
        [HttpPost("{id:int}/tags/{tagId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddTag(int id, int tagId, [FromQuery] int userId)
        {
            if (!await IsAdmin(userId))
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "רק אדמינית יכולה לשנות תגיות" });

            var trip = await context.Trips.Include(t => t.Tags).FirstOrDefaultAsync(t => t.Id == id);
            if (trip == null)
                return NotFound(new { message = $"טיול עם מזהה {id} לא נמצא" });

            var tag = await context.Tags.FindAsync(tagId);
            if (tag == null)
                return NotFound(new { message = $"תגית עם מזהה {tagId} לא נמצאה" });

            if (trip.Tags.Any(g => g.Id == tagId))
                return Conflict(new { message = "התגית כבר משויכת לטיול" });

            trip.Tags.Add(tag);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /trips/5/tags/2?userId=1 - הסרת תגית מטיול
        [HttpDelete("{id:int}/tags/{tagId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveTag(int id, int tagId, [FromQuery] int userId)
        {
            if (!await IsAdmin(userId))
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "רק אדמינית יכולה לשנות תגיות" });

            var trip = await context.Trips.Include(t => t.Tags).FirstOrDefaultAsync(t => t.Id == id);
            if (trip == null)
                return NotFound(new { message = $"טיול עם מזהה {id} לא נמצא" });

            var tag = trip.Tags.FirstOrDefault(g => g.Id == tagId);
            if (tag == null)
                return NotFound(new { message = "התגית לא משויכת לטיול הזה" });

            trip.Tags.Remove(tag);
            await context.SaveChangesAsync();
            return NoContent();
        }

        //פונקציות עזר
        //בדיקה אם המשתמש הוא אדמין
        private async Task<bool> IsAdmin(int userId)
        {
            return await context.Users.AnyAsync(u => u.Id == userId && u.Role == UserRole.Admin);
        }
        //בודקת אם יש לטיול הזמנות פעילות
        private async Task<bool> HasRegistrations(int tripId)
        {
            return await context.Bookings.AnyAsync(b => b.TripId == tripId && b.Status == BookingStatus.Active);
        }







    }
}
