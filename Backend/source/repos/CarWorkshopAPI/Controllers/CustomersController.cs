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
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all customers in the system.
        /// </summary>
        /// <response code="200">List of customers retrieved successfully.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers()
        {
            return await _context.Customers.ToListAsync();
        }

        /// <summary>
        /// Get a specific customer by their ID.
        /// </summary>
        /// <param name="id">The customer's ID.</param>
        /// <response code="200">Customer found.</response>
        /// <response code="404">Customer not found.</response>
        // GET: api/CustomerContacts/byCustomer/5
        [HttpGet("byCustomer/{customerID}")]
        public async Task<ActionResult<IEnumerable<CustomerContact>>> GetContactsByCustomer(int customerID)
        {
            var contacts = await _context.CustomerContacts
                .Where(c => c.CustomerID == customerID)
                .ToListAsync();

            if (contacts == null || !contacts.Any())
            {
                return NotFound();
            }

            return contacts;
        }


        /// <summary>
        /// Update an existing customer's details.
        /// </summary>
        /// <param name="id">The customer's ID.</param>
        /// <param name="customer">The updated customer object.</param>
        /// <response code="204">Customer updated successfully.</response>
        /// <response code="400">The provided ID does not match the customer's ID.</response>
        /// <response code="404">Customer not found.</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCustomer(int id, Customer customer)
        {
            if (id != customer.CustomerID) return BadRequest("ID mismatch.");
            _context.Entry(customer).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Create a new customer.
        /// </summary>
        /// <param name="customer">The customer object to create.</param>
        /// <response code="201">Customer created successfully.</response>
        [HttpPost]
        public async Task<ActionResult<Customer>> PostCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCustomers), new { id = customer.CustomerID }, customer);
        }

        /// <summary>
        /// Delete a customer by their ID.
        /// </summary>
        /// <param name="id">The customer's ID.</param>
        /// <response code="204">Customer deleted successfully.</response>
        /// <response code="404">Customer not found.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound();

            _context.Customers.Remove(customer);
            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Cannot delete this customer because they have related records (vehicles, projects, tasks, invoices, etc.).");
            }
        }


        private bool CustomerExists(int id) =>
            _context.Customers.Any(e => e.CustomerID == id);
    }
}
