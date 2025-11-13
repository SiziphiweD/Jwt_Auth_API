using System.ComponentModel.DataAnnotations;

namespace JwtAuthAPI.DTOs
{
    /// <summary>
    /// Data transfer object for updating user information
    /// </summary>
    public class UpdateUserDto
    {
        /// <summary>
        /// User's first name (optional)
        /// </summary>
        [StringLength(100, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 100 characters")]
        public string? FirstName { get; set; }

        /// <summary>
        /// User's last name (optional)
        /// </summary>
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 100 characters")]
        public string? LastName { get; set; }

        /// <summary>
        /// User's password (optional)
        /// </summary>
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        public string? Password { get; set; }
    }
}