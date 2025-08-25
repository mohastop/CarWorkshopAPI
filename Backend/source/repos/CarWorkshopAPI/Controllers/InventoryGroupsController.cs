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
    public class InventoryGroupsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InventoryGroupsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Get all inventory groups.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryGroup>>> GetInventoryGroups()
        {
            return await _context.InventoryGroups.ToListAsync();
        }

        /// <summary>Get a specific inventory group by ID.</summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryGroup>> GetInventoryGroup(int id)
        {
            var group = await _context.InventoryGroups.FindAsync(id);
            if (group == null) return NotFound();
            return group;
        }

        /// <summary>Update an inventory group.</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventoryGroup(int id, InventoryGroup group)
        {
            if (id != group.GroupID) return BadRequest("ID mismatch.");
            _context.Entry(group).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventoryGroupExists(id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        /// <summary>Create a new inventory group.</summary>
        [HttpPost]
        public async Task<ActionResult<InventoryGroup>> PostInventoryGroup(InventoryGroup group)
        {
            _context.InventoryGroups.Add(group);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetInventoryGroup), new { id = group.GroupID }, group);
        }

        /// <summary>Delete an inventory group by ID.</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventoryGroup(int id)
        {
            var group = await _context.InventoryGroups.FindAsync(id);
            if (group == null) return NotFound();

            _context.InventoryGroups.Remove(group);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool InventoryGroupExists(int id) =>
            _context.InventoryGroups.Any(e => e.GroupID == id);
    }
}
