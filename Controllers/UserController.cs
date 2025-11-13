using JwtAuthAPI.Data;
using JwtAuthAPI.DTOs;
using JwtAuthAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace JwtAuthAPI.Controllers
{
    /// <summary>
    /// Controller for managing users (requires authentication)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require JWT for all actions
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the UserController
        /// </summary>
        /// <param name="context">Database context</param>
        public UserController(AppDbContext context)
        {
            _context = context;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }

        /// <summary>
        /// Create a new user (requires authentication)
        /// </summary>
        /// <param name="dto">User information to create</param>
        /// <returns>Success message</returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            var creatorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("Email already exists");

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password),
                CreatedById = creatorId
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "User created successfully!" });
        }

        /// <summary>
        /// Update a user (requires authentication)
        /// </summary>
        /// <param name="id">User ID to update</param>
        /// <param name="dto">Updated user information</param>
        /// <returns>Success message</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound("User not found");

            if (!string.IsNullOrEmpty(dto.FirstName)) user.FirstName = dto.FirstName;
            if (!string.IsNullOrEmpty(dto.LastName)) user.LastName = dto.LastName;
            if (!string.IsNullOrEmpty(dto.Password)) user.PasswordHash = HashPassword(dto.Password);

            await _context.SaveChangesAsync();
            return Ok(new { Message = "User updated successfully!" });
        }

        /// <summary>
        /// Get all users (requires authentication)
        /// </summary>
        /// <returns>List of all users</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .Select(u => new { u.Id, u.FirstName, u.LastName, u.Email, CreatedById = u.CreatedById })
                .ToListAsync();

            return Ok(users);
        }

        /// <summary>
        /// Get all users created by the logged-in user (requires authentication)
        /// </summary>
        /// <returns>List of users</returns>
        [HttpGet("myusers")]
        public async Task<IActionResult> GetMyUsers()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var users = await _context.Users
                .Where(u => u.CreatedById == userId)
                .Select(u => new { u.Id, u.FirstName, u.LastName, u.Email })
                .ToListAsync();

            return Ok(users);
        }

        /// <summary>
        /// Get a single user by ID (requires authentication)
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User information</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new { u.Id, u.FirstName, u.LastName, u.Email, CreatedById = u.CreatedById })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        /// <summary>
        /// Delete a user (requires authentication)
        /// </summary>
        /// <param name="id">User ID to delete</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound("User not found");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "User deleted successfully!" });
        }
    }
}
