using System;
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
    public class InventoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InventoryController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Get all inventory items.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Inventory>>> GetInventory()
        {
            return await _context.Inventory.ToListAsync();
        }

        /// <summary>Get a specific inventory item by ID.</summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Inventory>> GetInventory(int id)
        {
            var item = await _context.Inventory.FindAsync(id);
            if (item == null) return NotFound();
            return item;
        }

        /// <summary>Update an inventory item.</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventory(int id, Inventory inventory)
        {
            if (id != inventory.InventoryID) return BadRequest("ID mismatch.");
            _context.Entry(inventory).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventoryExists(id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        /// <summary>Add a new inventory item.</summary>
        [HttpPost]
        public async Task<ActionResult<Inventory>> PostInventory(Inventory inventory)
        {
            _context.Inventory.Add(inventory);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetInventory), new { id = inventory.InventoryID }, inventory);
        }

        /// <summary>Delete an inventory item by ID.</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var inventory = await _context.Inventory.FindAsync(id);
            if (inventory == null)
                return NotFound();

            try
            {
                _context.Inventory.Remove(inventory);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Cannot delete this inventory item because it is used in other records.");
            }
        }


        private bool InventoryExists(int id) =>
            _context.Inventory.Any(e => e.InventoryID == id);
    }
}
