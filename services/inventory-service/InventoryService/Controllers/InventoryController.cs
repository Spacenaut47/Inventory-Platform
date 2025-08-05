using Microsoft.AspNetCore.Mvc;
using InventoryService.Data;
using InventoryService.Models;
using InventoryService.Dtos;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly DataContext _context;

        public InventoryController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("{productId}")]
        public async Task<ActionResult<InventoryItem>> GetInventory(int productId)
        {
            var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult> AddInventory(AddInventoryItemDto dto)
        {
            var item = new InventoryItem
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };
            _context.InventoryItems.Add(item);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetInventory), new { productId = item.ProductId }, item);
        }

        [HttpPut("{productId}")]
        public async Task<ActionResult> UpdateInventory(int productId, UpdateInventoryDto dto)
        {
            var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
            if (item == null) return NotFound();

            item.Quantity = dto.Quantity;
            item.LastUpdated = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{productId}")]
        public async Task<ActionResult> DeleteInventory(int productId)
        {
            var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
            if (item == null) return NotFound();

            _context.InventoryItems.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
