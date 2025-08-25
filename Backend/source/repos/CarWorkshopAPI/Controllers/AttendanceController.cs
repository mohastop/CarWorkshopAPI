using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarWorkshopAPI.Models;

namespace CarWorkshopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AttendanceController(AppDbContext db) => _db = db;

        public record CheckInDto(int EmployeeID, string? Notes);
        public record CheckOutDto(int EmployeeID);

        /// <summary>
        /// Check in an employee for the day.  
        /// Prevents multiple open sessions for the same employee.
        /// </summary>
        /// <param name="dto">Employee ID and optional notes for the shift.</param>
        /// <response code="201">Employee successfully checked in.</response>
        /// <response code="400">Employee already has an active attendance record.</response>
        [HttpPost("check-in")]
        public async Task<ActionResult<Attendance>> CheckIn([FromBody] CheckInDto dto)
        {
            var hasOpen = await _db.Attendances
                .AnyAsync(a => a.EmployeeID == dto.EmployeeID && a.CheckOutAt == null);
            if (hasOpen) return BadRequest("Employee already has an open attendance.");

            var a = new Attendance
            {
                EmployeeID = dto.EmployeeID,
                CheckInAt = DateTime.UtcNow,
                Notes = dto.Notes
            };
            _db.Attendances.Add(a);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = a.AttendanceID }, a);
        }

        /// <summary>
        /// Check out an employee and close their latest open attendance session.
        /// </summary>
        /// <param name="dto">Employee ID to check out.</param>
        /// <response code="204">Employee successfully checked out.</response>
        /// <response code="400">No active attendance found for the employee.</response>
        [HttpPost("check-out")]
        public async Task<ActionResult> CheckOut([FromBody] CheckOutDto dto)
        {
            var open = await _db.Attendances
                .Where(a => a.EmployeeID == dto.EmployeeID && a.CheckOutAt == null)
                .OrderByDescending(a => a.CheckInAt)
                .FirstOrDefaultAsync();

            if (open is null) return BadRequest("No open attendance to close.");

            open.CheckOutAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Get a specific attendance record by its ID.
        /// </summary>
        /// <param name="id">Attendance ID.</param>
        /// <response code="200">Attendance record found.</response>
        /// <response code="404">Attendance record not found.</response>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Attendance>> GetById(int id)
        {
            var a = await _db.Attendances.FindAsync(id);
            return a is null ? NotFound() : a;
        }

        /// <summary>
        /// List attendance records, optionally filtered by employee and date range.
        /// </summary>
        /// <param name="employeeId">Filter by specific employee ID.</param>
        /// <param name="from">Start date (UTC).</param>
        /// <param name="to">End date (UTC).</param>
        /// <response code="200">List of attendance records.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Attendance>>> List(
            [FromQuery] int? employeeId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var q = _db.Attendances.AsNoTracking().AsQueryable();
            if (employeeId.HasValue) q = q.Where(a => a.EmployeeID == employeeId);
            if (from.HasValue) q = q.Where(a => a.CheckInAt >= from.Value);
            if (to.HasValue) q = q.Where(a => a.CheckInAt <= to.Value);

            var items = await q.OrderByDescending(a => a.CheckInAt).ToListAsync();
            return Ok(items);
        }
    }
}
