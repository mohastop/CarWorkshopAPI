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
    public class TaskLinesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskLinesController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Get all task lines.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskLine>>> GetTaskLines()
        {
            return await _context.TaskLines.ToListAsync();
        }

        /// <summary>Get a specific task line by ID.</summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskLine>> GetTaskLine(int id)
        {
            var line = await _context.TaskLines.FindAsync(id);
            if (line == null) return NotFound();
            return line;
        }

        /// <summary>Update a task line.</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTaskLine(int id, TaskLine line)
        {
            if (id != line.TaskLineID) return BadRequest("ID mismatch.");
            _context.Entry(line).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaskLineExists(id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        /// <summary>Create a new task line.</summary>
        [HttpPost]
        public async Task<ActionResult<TaskLine>> PostTaskLine(TaskLine line)
        {
            _context.TaskLines.Add(line);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTaskLine), new { id = line.TaskLineID }, line);
        }

        /// <summary>Delete a task line by ID.</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTaskLine(int id)
        {
            var line = await _context.TaskLines.FindAsync(id);
            if (line == null) return NotFound();

            _context.TaskLines.Remove(line);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool TaskLineExists(int id) =>
            _context.TaskLines.Any(e => e.TaskLineID == id);
    }
}
