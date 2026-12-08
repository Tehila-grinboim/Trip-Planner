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

        [HttpGet("{id}")]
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