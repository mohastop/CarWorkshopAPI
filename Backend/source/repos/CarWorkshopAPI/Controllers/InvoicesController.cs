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
    public class InvoicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvoicesController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // CRUD
        // =========================

        /// <summary>
        /// Returns all invoices.
        /// </summary>
        /// <response code="200">List of invoices.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoices()
        {
            return await _context.Invoices.ToListAsync();
        }

        /// <summary>
        /// Returns a single invoice by ID.
        /// </summary>
        /// <param name="id">Invoice ID.</param>
        /// <response code="200">Invoice found.</response>
        /// <response code="404">Invoice not found.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<Invoice>> GetInvoice(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();
            return invoice;
        }

        /// <summary>
        /// Updates an existing invoice.
        /// </summary>
        /// <param name="id">Invoice ID.</param>
        /// <param name="invoice">Updated invoice object.</param>
        /// <response code="204">Invoice updated successfully.</response>
        /// <response code="400">ID mismatch or invalid data.</response>
        /// <response code="404">Invoice not found.</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInvoice(int id, Invoice invoice)
        {
            if (id != invoice.InvoiceID) return BadRequest("ID mismatch.");
            _context.Entry(invoice).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InvoiceExists(id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Creates a new invoice manually.
        /// </summary>
        /// <param name="invoice">Invoice object to create.</param>
        /// <response code="201">Invoice created successfully.</response>
        [HttpPost]
        public async Task<ActionResult<Invoice>> PostInvoice(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetInvoice), new { id = invoice.InvoiceID }, invoice);
        }

        /// <summary>
        /// Deletes an invoice by ID.
        /// </summary>
        /// <param name="id">Invoice ID.</param>
        /// <response code="204">Invoice deleted successfully.</response>
        /// <response code="404">Invoice not found.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null)
                return NotFound();

            try
            {
                _context.Invoices.Remove(invoice);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Cannot delete this invoice because it has related invoice lines or references.");
            }
        }


        private bool InvoiceExists(int id) =>
            _context.Invoices.Any(e => e.InvoiceID == id);

        // =========================
        // Extras
        // =========================

        /// <summary>
        /// Returns an invoice with its associated invoice lines.
        /// </summary>
        /// <param name="id">Invoice ID.</param>
        /// <response code="200">Invoice and lines returned.</response>
        /// <response code="404">Invoice not found.</response>
        [HttpGet("{id}/details")]
        public async Task<ActionResult<object>> GetInvoiceWithLines(int id)
        {
            var invoice = await _context.Invoices
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.InvoiceID == id);

            if (invoice == null) return NotFound();

            var lines = await _context.InvoiceLines
                .AsNoTracking()
                .Where(l => l.InvoiceID == id)
                .ToListAsync();

            return Ok(new { invoice, lines });
        }

        // =========================
        // Special: Create invoice from a single Task
        // =========================

        /// <summary>
        /// Creates an invoice from all TaskLines of a specific Task.
        /// Skips TaskLines already invoiced.
        /// </summary>
        /// <param name="taskId">TaskService ID.</param>
        /// <response code="201">Invoice created successfully.</response>
        /// <response code="400">No TaskLines found or total amount is 0.</response>
        /// <response code="404">Task not found.</response>
        [HttpPost("from-task/{taskId:int}")]
        public async Task<ActionResult<Invoice>> CreateFromTask(int taskId)
        {
            // Load task
            var task = await _context.Tasks
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TaskID == taskId);
            if (task == null) return NotFound($"Task {taskId} not found.");

            // Load task lines
            var taskLines = await _context.TaskLines
                .AsNoTracking()
                .Where(tl => tl.TaskID == taskId)
                .ToListAsync();
            if (taskLines.Count == 0)
                return BadRequest($"Task {taskId} has no TaskLines to invoice.");

            var invoice = new Invoice
            {
                CustomerID = task.CustomerID,
                DateIssued = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.Date.AddDays(7),
                Status = "Unpaid",
                Notes = $"Auto-generated from Task #{task.TaskID}"
            };

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync(); // generate InvoiceID

                decimal total = 0m;

                foreach (var tl in taskLines)
                {
                    // Skip if already invoiced 
                    bool alreadyInvoiced = await _context.InvoiceLines
                        .AsNoTracking()
                        .AnyAsync(il => il.TaskLineID == tl.TaskLineID);
                    if (alreadyInvoiced) continue;

                    var lineTotal = tl.LineTotal != 0 ? tl.LineTotal : (tl.Quantity * tl.UnitPrice);

                    var il = new InvoiceLine
                    {
                        InvoiceID = invoice.InvoiceID,
                        TaskLineID = tl.TaskLineID,
                        InventoryID = tl.InventoryID,
                        Description = string.IsNullOrWhiteSpace(tl.Description)
                                        ? $"TaskLine #{tl.TaskLineID}"
                                        : tl.Description,
                        Quantity = tl.Quantity,
                        UnitPrice = tl.UnitPrice,
                        LineTotal = lineTotal
                    };

                    total += lineTotal;
                    _context.InvoiceLines.Add(il);
                }

                if (total == 0)
                    return BadRequest("Calculated total is 0. Ensure TaskLines have Quantity/UnitPrice/LineTotal.");

                invoice.TotalAmount = total;
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return CreatedAtAction(nameof(GetInvoice), new { id = invoice.InvoiceID }, invoice);
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        // =========================
        // Special: Create invoice from a Project
        // =========================

        /// <summary>
        /// Creates an invoice from all TaskLines under a specific Project.
        /// Skips TaskLines already invoiced.
        /// </summary>
        /// <param name="projectId">Project ID.</param>
        /// <response code="201">Invoice created successfully.</response>
        /// <response code="400">No TaskLines found or total amount is 0.</response>
        /// <response code="404">Project not found.</response>
        [HttpPost("from-project/{projectId:int}")]
        public async Task<ActionResult<Invoice>> CreateFromProject(int projectId)
        {
            // Load project
            var project = await _context.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProjectID == projectId);
            if (project == null) return NotFound($"Project {projectId} not found.");

            // Load all tasks for project
            var taskIds = await _context.Tasks
                .AsNoTracking()
                .Where(t => t.ProjectID == projectId)
                .Select(t => t.TaskID)
                .ToListAsync();
            if (taskIds.Count == 0)
                return BadRequest($"Project {projectId} has no tasks.");

            // Load all task lines under those tasks
            var taskLines = await _context.TaskLines
                .AsNoTracking()
                .Where(tl => taskIds.Contains(tl.TaskID))
                .ToListAsync();
            if (taskLines.Count == 0)
                return BadRequest($"Project {projectId} tasks have no TaskLines to invoice.");

            var invoice = new Invoice
            {
                CustomerID = project.CustomerID,
                DateIssued = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.Date.AddDays(7),
                Status = "Unpaid",
                Notes = $"Auto-generated from Project #{project.ProjectID}"
            };

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();

                decimal total = 0m;

                foreach (var tl in taskLines)
                {
                    bool alreadyInvoiced = await _context.InvoiceLines
                        .AsNoTracking()
                        .AnyAsync(il => il.TaskLineID == tl.TaskLineID);
                    if (alreadyInvoiced) continue;

                    var lineTotal = tl.LineTotal != 0 ? tl.LineTotal : (tl.Quantity * tl.UnitPrice);

                    var il = new InvoiceLine
                    {
                        InvoiceID = invoice.InvoiceID,
                        TaskLineID = tl.TaskLineID,
                        InventoryID = tl.InventoryID,
                        Description = string.IsNullOrWhiteSpace(tl.Description)
                                        ? $"TaskLine #{tl.TaskLineID}"
                                        : tl.Description,
                        Quantity = tl.Quantity,
                        UnitPrice = tl.UnitPrice,
                        LineTotal = lineTotal
                    };

                    total += lineTotal;
                    _context.InvoiceLines.Add(il);
                }

                if (total == 0)
                    return BadRequest("Calculated total is 0. Ensure TaskLines have Quantity/UnitPrice/LineTotal.");

                invoice.TotalAmount = total;
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return CreatedAtAction(nameof(GetInvoice), new { id = invoice.InvoiceID }, invoice);
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}
