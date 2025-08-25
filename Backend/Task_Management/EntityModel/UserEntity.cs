using System.ComponentModel.DataAnnotations;
using Task_Management.Constants;

namespace Task_Management.EntityModel
{
    public class UserEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(50)]
        public string Email { get; set; }  // ✅ Required & unique

        [Required, MaxLength(255)]
        public string Password { get; set; }  // ✅ Required (can hash later)

        [Required]
        public UserRole Role { get; set; } = UserRole.User;  // Default to User

        public bool IsActive { get; set; } = true;

        public bool IsDelete { get; set; } = false;

        // Navigation
        public ICollection<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();
    }
}
