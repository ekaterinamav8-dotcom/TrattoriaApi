using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TrattoriaApi.Data;


using TrattoriaApi.Models.Models;

namespace TrattoriaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private readonly TrattoriaBDContext _context;

        public GuestsController(TrattoriaBDContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetGuests()
        {
            return Ok(await _context.Guests.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGuest(int id)
        {
            var guest = await _context.Guests.FindAsync(id);
            if (guest == null) return NotFound();
            return Ok(guest);
        }

        [HttpPost]
        public async Task<IActionResult> AddGuest([FromBody] Guest guest)
        {
            if (string.IsNullOrWhiteSpace(guest.FirstName) ||
                string.IsNullOrWhiteSpace(guest.LastName) ||
                string.IsNullOrWhiteSpace(guest.Phone))
                return BadRequest(new { message = "Имя, фамилия и телефон обязательны" });

            if (await _context.Guests.AnyAsync(g => g.Phone == guest.Phone))
                return Conflict(new { message = "Гость с таким телефоном уже есть" });

            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetGuest), new { id = guest.GuestId }, guest);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(int id, [FromBody] Guest guest)
        {
            if (id != guest.GuestId) return BadRequest();

            _context.Entry(guest).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            try
            {
                
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC booking.sp_DeleteGuestCascade @GuestID",
                    new SqlParameter("@GuestID", id));
                return Ok(new { message = "Гость и его заказы удалены" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}