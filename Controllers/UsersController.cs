using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlannerApi.Data;
using TripPlannerApi.DTOs;
using TripPlannerApi.Helpers;
using TripPlannerApi.Models;
using static TripPlannerApi.Models.Enums;

namespace TripPlannerApi.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController(TripContext context) : ControllerBase
    {
        // POST /users - הרשמה
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<UserDto>> Register([FromBody] RegisterDto dto)
        {
            // חוק עסק: שם משתמש כבר קיים
            bool exists = await context.Users.AnyAsync(u => u.Name == dto.Name);
            if (exists)
                return Conflict("שם המשתמש כבר קיים");

            // יוצרים משתמשת חדשה עם סיסמה מוצפנת
            var user = new User
            {
                Name = dto.Name,
                FullName = dto.FullName,
                PasswordHash = PasswordHelper.Hash(dto.Password),
                Role = UserRole.User
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            // מחזירים בלי סיסמה
            var result = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                FullName = user.FullName,
                Role = user.Role.ToString()
            };

            return StatusCode(201, result);
        }
        [HttpPost("/login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto>> Login([FromBody] LoginDto dto)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Name == dto.Name);

            if (user == null || !PasswordHelper.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("שם משתמש או סיסמה שגויים");

            return Ok(new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                FullName = user.FullName,
                Role = user.Role.ToString()
            });
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserDto>>> GetAll()
        {
            var users = await context.Users.AsNoTracking().Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                FullName = u.FullName,
                Role = u.Role.ToString()
            })
                .ToListAsync();

            return Ok(users);
        }

        // GET /users/inactive - משתמשות שאין להן אף הזמנה פעילה
        [HttpGet("inactive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserDto>>> GetInactive()
        {
            var users = await context.Users
                .AsNoTracking()
                .Where(u => !u.Bookings.Any(b => b.Status == BookingStatus.Active))
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    FullName = u.FullName,
                    Role = u.Role.ToString()
                })
                .ToListAsync();

            return Ok(users);
        }

        // GET /users/5/history - כל ההזמנות של משתמשת, כולל מבוטלות
        [HttpGet("{id}/history")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<BookingDto>>> GetHistory(int id)
        {
            // משתמשת לא קיימת
            bool exists = await context.Users.AnyAsync(u => u.Id == id);
            if (!exists)
                return NotFound("המשתמשת לא נמצאה");

            var history = await context.Bookings
                .AsNoTracking()
                .Where(b => b.UserId == id)
                .OrderByDescending(b => b.CreatedAt)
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

            return Ok(history);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            var user = await context.Users.FindAsync(id);

            if (user == null)
                return NotFound("המשתמשת לא נמצאה");

            return Ok(new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                FullName = user.FullName,
                Role = user.Role.ToString()
            });
        }
    }
}