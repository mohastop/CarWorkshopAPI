using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarWorkshopAPI.Models;

namespace CarWorkshopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryGroupItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InventoryGroupItemsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Get all inventory group items.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryGroupItem>>> GetInventoryGroupItems()
        {
            return await _context.InventoryGroupItems.ToListAsync();
        }

        /// <summary>Get a specific inventory group item by composite key.</summary>
        [HttpGet("{inventoryId}/{groupId}")]
        public async Task<ActionResult<InventoryGroupItem>> GetInventoryGroupItem(int inventoryId, int groupId)
        {
            var item = await _context.InventoryGroupItems.FindAsync(inventoryId, groupId);

            if (item == null)
                return NotFound();

            return item;
        }

        /// <summary>Update an inventory group item.</summary>
        [HttpPut("{inventoryId}/{groupId}")]
        public async Task<IActionResult> PutInventoryGroupItem(int inventoryId, int groupId, InventoryGroupItem item)
        {
            if (inventoryId != item.InventoryID || groupId != item.GroupID)
                return BadRequest("Composite key mismatch.");

            _context.Entry(item).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventoryGroupItemExists(inventoryId, groupId))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>Create a new inventory group item.</summary>
        [HttpPost]
        public async Task<ActionResult<InventoryGroupItem>> PostInventoryGroupItem(InventoryGroupItem item)
        {
            _context.InventoryGroupItems.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetInventoryGroupItem),
                new { inventoryId = item.InventoryID, groupId = item.GroupID }, item);
        }

        /// <summary>Delete an inventory group item by composite key.</summary>
        [HttpDelete("{inventoryId}/{groupId}")]
        public async Task<IActionResult> DeleteInventoryGroupItem(int inventoryId, int groupId)
        {
            var item = await _context.InventoryGroupItems.FindAsync(inventoryId, groupId);
            if (item == null)
                return NotFound();

            _context.InventoryGroupItems.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InventoryGroupItemExists(int inventoryId, int groupId) =>
            _context.InventoryGroupItems.Any(e => e.InventoryID == inventoryId && e.GroupID == groupId);
    }
}
