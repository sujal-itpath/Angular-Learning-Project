using System.ComponentModel.DataAnnotations;

namespace Task_Management.EntityModel
{
    public class StatusEntity
    {
        [Key]
        public int Id { get; set; } 

        [Required, MaxLength(50)]
        public string Name { get; set; }

        // Navigation
        public ICollection<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();
    }
}
