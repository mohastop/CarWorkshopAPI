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
    public class InvoiceLinesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvoiceLinesController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all invoice lines.
        /// </summary>
        /// <response code="200">List of invoice lines retrieved successfully.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvoiceLine>>> GetInvoiceLines()
        {
            return await _context.InvoiceLines.ToListAsync();
        }

        /// <summary>
        /// Get a specific invoice line by ID.
        /// </summary>
        /// <param name="id">The invoice line's ID.</param>
        /// <response code="200">Invoice line found.</response>
        /// <response code="404">Invoice line not found.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceLine>> GetInvoiceLine(int id)
        {
            var invoiceLine = await _context.InvoiceLines.FindAsync(id);
            if (invoiceLine == null)
                return NotFound();

            return invoiceLine;
        }

        /// <summary>
        /// Update an existing invoice line.
        /// </summary>
        /// <param name="id">The invoice line's ID.</param>
        /// <param name="invoiceLine">The updated invoice line object.</param>
        /// <response code="204">Invoice line updated successfully.</response>
        /// <response code="400">The provided ID does not match the invoice line's ID.</response>
        /// <response code="404">Invoice line not found.</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInvoiceLine(int id, InvoiceLine invoiceLine)
        {
            if (id != invoiceLine.LineID)
                return BadRequest("ID mismatch.");

            _context.Entry(invoiceLine).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InvoiceLineExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Create a new invoice line.
        /// </summary>
        /// <param name="invoiceLine">The invoice line object to create.</param>
        /// <response code="201">Invoice line created successfully.</response>
        [HttpPost]
        public async Task<ActionResult<InvoiceLine>> PostInvoiceLine(InvoiceLine invoiceLine)
        {
            _context.InvoiceLines.Add(invoiceLine);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetInvoiceLine), new { id = invoiceLine.LineID }, invoiceLine);
        }

        /// <summary>
        /// Delete an invoice line by ID.
        /// </summary>
        /// <param name="id">The invoice line's ID.</param>
        /// <response code="204">Invoice line deleted successfully.</response>
        /// <response code="404">Invoice line not found.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoiceLine(int id)
        {
            var invoiceLine = await _context.InvoiceLines.FindAsync(id);
            if (invoiceLine == null)
                return NotFound();

            _context.InvoiceLines.Remove(invoiceLine);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InvoiceLineExists(int id) =>
            _context.InvoiceLines.Any(e => e.LineID == id);
    }
}
