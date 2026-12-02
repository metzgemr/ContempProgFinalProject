using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContempProgFinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoriteBreakfastsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FavoriteBreakfastsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FavoriteBreakfast>>> GetFavoriteBreakfasts(
            [FromQuery] int? id)
        {
            if (id is null or 0)
            {
                return await _context.FavoriteBreakfasts
                    .OrderBy(breakfast => breakfast.Id)
                    .Take(5)
                    .ToListAsync();
            }

            var breakfastById = await _context.FavoriteBreakfasts.FindAsync(id.Value);

            if (breakfastById is null)
            {
                return NotFound($"Favorite breakfast with ID {id.Value} was not found.");
            }

            return Ok(new List<FavoriteBreakfast> { breakfastById });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<FavoriteBreakfast>> GetFavoriteBreakfastById(int id)
        {
            var breakfast = await _context.FavoriteBreakfasts.FindAsync(id);

            if (breakfast is null)
            {
                return NotFound();
            }

            return Ok(breakfast);
        }

        [HttpPost]
        public async Task<ActionResult<FavoriteBreakfast>> CreateFavoriteBreakfast(
            [FromBody] FavoriteBreakfast breakfast)
        {
            breakfast.Id = 0;

            _context.FavoriteBreakfasts.Add(breakfast);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetFavoriteBreakfastById),
                new { id = breakfast.Id },
                breakfast);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateFavoriteBreakfast(
            int id,
            [FromBody] FavoriteBreakfast updatedBreakfast)
        {
            if (id != updatedBreakfast.Id)
            {
                return BadRequest("Route ID does not match the FavoriteBreakfast ID.");
            }

            var existingBreakfast = await _context.FavoriteBreakfasts.FindAsync(id);

            if (existingBreakfast is null)
            {
                return NotFound();
            }

            existingBreakfast.Name = updatedBreakfast.Name;
            existingBreakfast.MainIngredient = updatedBreakfast.MainIngredient;
            existingBreakfast.Rating = updatedBreakfast.Rating;
            existingBreakfast.Description = updatedBreakfast.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteFavoriteBreakfast(int id)
        {
            var breakfast = await _context.FavoriteBreakfasts.FindAsync(id);

            if (breakfast is null)
            {
                return NotFound();
            }

            _context.FavoriteBreakfasts.Remove(breakfast);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
