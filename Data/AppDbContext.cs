using Microsoft.EntityFrameworkCore;
using JwtAuthAPI.Models;

namespace JwtAuthAPI.Data
{
    /// <summary>
    /// Database context for the JWT Authentication API
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the AppDbContext
        /// </summary>
        /// <param name="options">Database context options</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>
        /// Gets or sets the Users database set
        /// </summary>
        public DbSet<User> Users { get; set; } = null!;
    }
}
