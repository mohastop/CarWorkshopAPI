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
    public class TaskServicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskServicesController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Get all task services.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskService>>> GetTasks()
        {
            return await _context.Tasks.ToListAsync();
        }

        /// <summary>Get a specific task service by ID.</summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskService>> GetTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            return task;
        }

        /// <summary>Update a task service.</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTask(int id, TaskService task)
        {
            if (id != task.TaskID) return BadRequest("ID mismatch.");
            _context.Entry(task).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaskExists(id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        /// <summary>Create a new task service.</summary>
        [HttpPost]
        public async Task<ActionResult<TaskService>> PostTask(TaskService task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTask), new { id = task.TaskID }, task);
        }

        /// <summary>Delete a task service by ID.</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            try
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Cannot delete this task because it is linked to other records.");
            }
        }


        private bool TaskExists(int id) =>
            _context.Tasks.Any(e => e.TaskID == id);
    }
}
