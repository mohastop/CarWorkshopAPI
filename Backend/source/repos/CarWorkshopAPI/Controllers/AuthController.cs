using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using CarWorkshopAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CarWorkshopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _cfg;

        public AuthController(AppDbContext db, IConfiguration cfg)
        {
            _db = db;
            _cfg = cfg;
        }

        public record LoginRequest(string Username, string Password);
        public record LoginResponse(string Token, int EmployeeID, string? Name, string? Role);

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Username and password are required.");

            var user = await _db.Employees.FirstOrDefaultAsync(e => e.Username == req.Username);
            if (user is null || string.IsNullOrEmpty(user.Password))
                return Unauthorized("Invalid credentials.");

            // If password stored as hash, verify, otherwise compare plain
            bool ok;
            try { ok = BCrypt.Net.BCrypt.Verify(req.Password, user.Password); }
            catch { ok = user.Password == req.Password; }

            if (!ok) return Unauthorized("Invalid credentials.");

            var token = GenerateToken(user);
            return Ok(new LoginResponse(token, user.EmployeeID, user.Name, user.Type));
        }

        private string GenerateToken(Employee user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.EmployeeID.ToString()),
                new(ClaimTypes.Name, user.Username ?? ""),
                new(ClaimTypes.Role, user.Type ?? "User")
            };

            var jwt = new JwtSecurityToken(
                issuer: _cfg["Jwt:Issuer"],
                audience: _cfg["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(_cfg["Jwt:ExpiresMinutes"] ?? "60")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}
