using Microsoft.AspNetCore.Mvc;
using RestaurantAPI.Dtos;
using RestaurantAPI.Entities;
using RestaurantAPI.Services;

namespace RestaurantAPI.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {

        private readonly OrderService _service;
        public OrdersController(OrderService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<ActionResult<List<Order>>> GetAll()
        {
            List<Order> orders = await _service.GetAllAsync();

            return Ok(orders);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetById(int id)
        {
            Order? orders = await _service.GetByID(id);
            if (orders is null)
            {
                return NotFound();
            }
            return Ok(orders);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) 
        {
            bool deleted = await _service.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpPost]
        public async Task<ActionResult<Order>> Create(CreateOrderDto dto)
        {
            try
            {
                Order created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {

                return BadRequest(ex.Message);
            }
            
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Order>> Update(int id, UpdateOrderDto dto) 
        {
            try
            {
                Order? updated = await _service.UpdateAsync(id, dto);
                if (updated is null)
                {
                    return NotFound();
                }
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {

                return BadRequest(ex.Message);
            }
        }
    }
}
