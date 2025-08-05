using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.Models;
using OrderService.DTOs;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly OrderContext _context;

    public OrderController(OrderContext context)
    {
        _context = context;
    }

    // GET: api/order
    [HttpGet]
    public IActionResult GetAllOrders()
    {
        var orders = _context.Orders.ToList();
        return Ok(orders);
    }

    // GET: api/order/5
    [HttpGet("{id}")]
    public IActionResult GetOrder(int id)
    {
        var order = _context.Orders.Find(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    // POST: api/order
    [HttpPost]
    public IActionResult CreateOrder(CreateOrderDto dto)
    {
        var order = new Order
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            CustomerName = dto.CustomerName
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    // PUT: api/order/5/status
    [HttpPut("{id}/status")]
    public IActionResult UpdateOrderStatus(int id, UpdateOrderStatusDto dto)
    {
        var order = _context.Orders.Find(id);
        if (order == null) return NotFound();

        order.Status = dto.Status;
        _context.SaveChanges();

        return NoContent();
    }

    // DELETE: api/order/5
    [HttpDelete("{id}")]
    public IActionResult DeleteOrder(int id)
    {
        var order = _context.Orders.Find(id);
        if (order == null) return NotFound();

        _context.Orders.Remove(order);
        _context.SaveChanges();

        return NoContent();
    }
}
