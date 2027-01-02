using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Dtos.Tasks
{
    public class UpdateTaskDto : AddTaskDto
    {
        [Range(1, long.MaxValue)]
        public long Id { get; set; }
    }
}