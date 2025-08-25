using System.ComponentModel.DataAnnotations;
using Task_Management.Constants;

namespace Task_Management.Dtos
{
    public class CreateUserDto
    {
        [Required, MaxLength(100)]
        public string Email { get; set; }
        public string Name { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        [Required]
        public UserRole Role { get; set; } = UserRole.User; // Default User
    }
}
