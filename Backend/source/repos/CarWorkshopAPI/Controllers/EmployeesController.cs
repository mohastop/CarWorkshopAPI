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
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all employees.
        /// </summary>
        /// <response code="200">List of employees retrieved successfully.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            return await _context.Employees.ToListAsync();
        }

        /// <summary>
        /// Get a specific employee by ID.
        /// </summary>
        /// <param name="id">The employee's ID.</param>
        /// <response code="200">Employee found.</response>
        /// <response code="404">Employee not found.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            return employee;
        }

        /// <summary>
        /// Update an employee's details.
        /// </summary>
        /// <param name="id">The employee's ID.</param>
        /// <param name="employee">The updated employee object.</param>
        /// <response code="204">Employee updated successfully.</response>
        /// <response code="400">The provided ID does not match the employee's ID.</response>
        /// <response code="404">Employee not found.</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployee(int id, Employee employee)
        {
            if (id != employee.EmployeeID) return BadRequest("ID mismatch.");
            _context.Entry(employee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Add a new employee.
        /// </summary>
        /// <param name="employee">The employee object to create.</param>
        /// <response code="201">Employee created successfully.</response>
        [HttpPost]
        public async Task<ActionResult<Employee>> PostEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.EmployeeID }, employee);
        }

        /// <summary>
        /// Delete an employee by ID.
        /// </summary>
        /// <param name="id">The employee's ID.</param>
        /// <response code="204">Employee deleted successfully.</response>
        /// <response code="404">Employee not found.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();

            try
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Cannot delete this employee because it is referenced in other records.");
            }
        }


        private bool EmployeeExists(int id) =>
            _context.Employees.Any(e => e.EmployeeID == id);
    }
}
