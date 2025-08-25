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
    public class CustomerContactsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerContactsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Get all customer contacts.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerContact>>> GetCustomerContacts()
        {
            return await _context.CustomerContacts.ToListAsync();
        }

        /// <summary>Get a specific customer contact by ID.</summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerContact>> GetCustomerContact(int id)
        {
            var contact = await _context.CustomerContacts.FindAsync(id);
            if (contact == null) return NotFound();
            return contact;
        }

        /// <summary>Update a customer contact.</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCustomerContact(int id, CustomerContact contact)
        {
            if (id != contact.ContactID) return BadRequest("ID mismatch.");
            _context.Entry(contact).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerContactExists(id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        /// <summary>Create a new customer contact.</summary>
        [HttpPost]
        public async Task<ActionResult<CustomerContact>> PostCustomerContact(CustomerContact contact)
        {
            _context.CustomerContacts.Add(contact);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCustomerContact), new { id = contact.ContactID }, contact);
        }

        /// <summary>Delete a customer contact by ID.</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomerContact(int id)
        {
            var contact = await _context.CustomerContacts.FindAsync(id);
            if (contact == null) return NotFound();

            _context.CustomerContacts.Remove(contact);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool CustomerContactExists(int id) =>
            _context.CustomerContacts.Any(e => e.ContactID == id);
    }
}
