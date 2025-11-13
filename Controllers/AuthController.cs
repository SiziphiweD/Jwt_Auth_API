using JwtAuthAPI.DTOs;
using JwtAuthAPI.Models;
using JwtAuthAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JwtAuthAPI.Data;
using System.Security.Cryptography;
using System.Text;

namespace JwtAuthAPI.Controllers
{
    /// <summary>
    /// Controller for handling user authentication operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        /// <summary>
        /// Initializes a new instance of the AuthController
        /// </summary>
        /// <param name="context">Database context</param>
        /// <param name="jwtService">JWT service for token generation</param>
        public AuthController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        /// <param name="dto">User registration information</param>
        /// <returns>JWT token upon successful registration</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("Email already exists");

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Generate token after registration
            var token = _jwtService.GenerateToken(user);

            return Ok(new { Message = "User registered successfully!", Token = token });
        }

        /// <summary>
        /// Login with email and password
        /// </summary>
        /// <param name="dto">Login credentials</param>
        /// <returns>JWT token upon successful login</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || user.PasswordHash != HashPassword(dto.Password))
                return BadRequest("Invalid credentials");

            var token = _jwtService.GenerateToken(user);

            return Ok(new { Message = "Login successful!", Token = token });
        }
    }
}
