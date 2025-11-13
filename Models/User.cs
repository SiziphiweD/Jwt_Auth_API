using System.ComponentModel.DataAnnotations;

namespace JwtAuthAPI.Models
{
    /// <summary>
    /// Represents a user in the system
    /// </summary>
    public class User
    {
        /// <summary>
        /// Unique identifier for the user
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// User's first name
        /// </summary>
        public required string FirstName { get; set; }

        /// <summary>
        /// User's last name
        /// </summary>
        public required string LastName { get; set; }

        /// <summary>
        /// User's email address
        /// </summary>
        public required string Email { get; set; }

        /// <summary>
        /// Hashed password for the user
        /// </summary>
        public required string PasswordHash { get; set; }

        /// <summary>
        /// ID of the user who created this user (for tracking purposes)
        /// </summary>
        public int? CreatedById { get; set; }

        /// <summary>
        /// Navigation property to the user who created this user
        /// </summary>
        public User? CreatedBy { get; set; }
    }
}
