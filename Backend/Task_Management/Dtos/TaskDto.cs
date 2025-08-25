namespace Task_Management.Dtos
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string TaskName { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int StatusId { get; set; }
        public int UserId { get; set; } 
        public bool CreatedByAdmin { get; set; }
    }
}
