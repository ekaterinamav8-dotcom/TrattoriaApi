using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrattoriaApi.Data; 
using TrattoriaApi.Models.Models;

namespace TrattoriaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly TrattoriaBDContext _context;

        public MenuController(TrattoriaBDContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetMenu()
        {
            var categories = await _context.Categories
                .Include(c => c.Dishes)
                .ToListAsync();
            return Ok(categories);
        }

        
        [HttpGet("dishes")]
        public async Task<IActionResult> GetAllDishes()
        {
            return Ok(await _context.Dishes.ToListAsync());
        }

        
        [HttpGet("dishes/{id}")]
        public async Task<IActionResult> GetDish(int id)
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish == null) return NotFound(new { message = "Блюдо не найдено" });
            return Ok(dish);
        }

        
        [HttpPost("dishes")]
        public async Task<IActionResult> AddDish([FromBody] Dish dish)
        {
            if (dish.Price <= 0)
                return BadRequest(new { message = "Цена должна быть положительной" });

            _context.Dishes.Add(dish);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDish), new { id = dish.DishId }, dish);
        }

        
        [HttpPut("dishes/{id}")]
        public async Task<IActionResult> UpdateDish(int id, [FromBody] Dish dish)
        {
            if (id != dish.DishId) return BadRequest();

            _context.Entry(dish).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        
        [HttpPatch("dishes/{id}/price")]
        public async Task<IActionResult> UpdatePrice(int id, [FromBody] decimal newPrice)
        {
            if (newPrice <= 0) return BadRequest(new { message = "Цена должна быть > 0" });

            var dish = await _context.Dishes.FindAsync(id);
            if (dish == null) return NotFound();

            dish.Price = newPrice;
            await _context.SaveChangesAsync();
            return Ok(dish);
        }

        
        [HttpDelete("dishes/{id}")]
        public async Task<IActionResult> DeleteDish(int id)
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish == null) return NotFound();

            _context.Dishes.Remove(dish);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}