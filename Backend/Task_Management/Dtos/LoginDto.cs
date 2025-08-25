using System.ComponentModel.DataAnnotations;

namespace Task_Management.Dtos
{
    public class LoginDto
    {
        [Required, MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
