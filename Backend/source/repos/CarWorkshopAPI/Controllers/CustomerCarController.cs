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
    public class CustomerCarsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerCarsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all customer cars.
        /// </summary>
        /// <response code="200">List of all customer cars retrieved successfully.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerCar>>> GetCustomerCars()
        {
            return await _context.CustomerCars.ToListAsync();
        }

        /// <summary>
        /// Get a specific customer car by ID.
        /// </summary>
        /// <param name="id">The car's ID.</param>
        /// <response code="200">Customer car found.</response>
        /// <response code="404">Customer car not found.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerCar>> GetCustomerCar(int id)
        {
            var car = await _context.CustomerCars.FindAsync(id);
            if (car == null) return NotFound();
            return car;
        }

        /// <summary>
        /// Update an existing customer's car details.
        /// </summary>
        /// <param name="id">The car's ID.</param>
        /// <param name="customerCar">The updated car object.</param>
        /// <response code="204">Car updated successfully.</response>
        /// <response code="400">The provided ID does not match the car's ID.</response>
        /// <response code="404">Car not found.</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCustomerCar(int id, CustomerCar car)
        {
            if (id != car.CarID) return BadRequest();

            var allowedTypes = new[] { "Petrol", "Hybrid", "Diesel", "Electric" };
            if (!allowedTypes.Contains(car.EngineType))
            {
                return BadRequest($"EngineType must be one of: {string.Join(", ", allowedTypes)}");
            }

            _context.Entry(car).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }


        /// <summary>
        /// Add a new car for a customer.
        /// </summary>
        /// <param name="customerCar">The car object to create.</param>
        /// <response code="201">Car added successfully.</response>
        [HttpPost]
        public async Task<ActionResult<CustomerCar>> PostCustomerCar(CustomerCar customerCar)
        {
            _context.CustomerCars.Add(customerCar);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCustomerCar), new { id = customerCar.CarID }, customerCar);
        }

        /// <summary>
        /// Delete a customer's car by ID.
        /// </summary>
        /// <param name="id">The car's ID.</param>
        /// <response code="204">Car deleted successfully.</response>
        /// <response code="404">Car not found.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomerCar(int id)
        {
            var car = await _context.CustomerCars.FindAsync(id);
            if (car == null) return NotFound();

            _context.CustomerCars.Remove(car);
            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                return BadRequest("Cannot delete this vehicle because it is linked to other records (tasks, invoices, etc.).");
            }
        }


        private bool CustomerCarExists(int id) =>
            _context.CustomerCars.Any(e => e.CarID == id);
    }
}
