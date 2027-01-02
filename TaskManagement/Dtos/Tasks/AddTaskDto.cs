using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Dtos.Tasks
{
    public class AddTaskDto
    {
        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public DateTime? FromDate { get; set; }

        [Required]
        public DateTime? ToDate { get; set; }

        [Range(1, long.MaxValue)]
        public long StatusId { get; set; }
    }
}