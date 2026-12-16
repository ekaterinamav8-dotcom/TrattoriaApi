using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TrattoriaApi.Data;

using TrattoriaApi.Models.Models;

namespace TrattoriaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly TrattoriaBDContext _context;

        public OrdersController(TrattoriaBDContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            try
            {
                
                var details = await _context.Database
                    .SqlQueryRaw<object>("EXEC booking.sp_GetOrderDetails @OrderID",
                        new SqlParameter("@OrderID", id))
                    .ToListAsync();
                return Ok(details);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] Order order)
        {
            order.OrderDate = DateTime.Now;
            order.Status = "open";
            order.TotalPrice = 0;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOrder), new { id = order.OrderId }, order);
        }

        [HttpPost("{orderId}/add-dish")]
        public async Task<IActionResult> AddDish(int orderId, [FromQuery] int dishId, [FromQuery] int quantity = 1)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC booking.sp_AddDishToOrder @OrderID, @DishID, @Quantity",
                    new SqlParameter("@OrderID", orderId),
                    new SqlParameter("@DishID", dishId),
                    new SqlParameter("@Quantity", quantity));
                return Ok(new { message = "Блюдо добавлено" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/close")]
        public async Task<IActionResult> CloseOrder(int id)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC booking.sp_CloseOrder @OrderID",
                    new SqlParameter("@OrderID", id));
                return Ok(new { message = "Заказ оплачен" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}