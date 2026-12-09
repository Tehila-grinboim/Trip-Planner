using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlannerApi.Data;
using TripPlannerApi.DTOs;

namespace TripPlannerApi.Controllers
{
    [ApiController]
    [Route("tags")]
    public class TagsController(TripContext context) : ControllerBase
    {
        // GET /tags - כל התגיות
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TagDto>>> GetAll()
        {
            var tags = await context.Tags
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .Select(g => new TagDto
                {
                    Id = g.Id,
                    Name = g.Name
                })
                .ToListAsync();

            return Ok(tags);
        }
    }
}
