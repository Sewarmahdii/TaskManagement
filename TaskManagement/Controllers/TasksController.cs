using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.DbContexts;
using TaskManagement.Dtos.Tasks;
using Task = TaskManagement.Models.Task;

namespace TaskManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly TaskManagementContext _context;

        public TasksController(TaskManagementContext context)
        {
            _context = context;
        }

        private long GetCurrentUserId()
        {
            return long.Parse(User.FindFirst("UserId")!.Value);
        }

        [HttpGet("GetByCriteria")]
        public IActionResult GetByCriteria([FromQuery] TaskCriteriaDto dto)
        {
            long userId = GetCurrentUserId();

            var query = _context.Tasks
                .Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(dto.Title))
            {
                query = query.Where(t =>
                    t.Title.ToLower().Contains(dto.Title.ToLower()));
            }

            if (dto.StatusId.HasValue)
            {
                query = query.Where(t =>
                    t.StatusId == dto.StatusId.Value);
            }

            var tasks = query.Select(t => new TaskResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                FromDate = t.FromDate,
                ToDate = t.ToDate,
                StatusId = t.StatusId,
                StatusName = t.Status.Name,
                UserId = t.UserId
            }).ToList();

            return Ok(tasks);
        }


        [HttpGet("GetById/{id}")]
        public IActionResult GetById(long id)
        {
            long userId = GetCurrentUserId();

            var task = _context.Tasks
                .Include(t => t.Status)
                .FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return NotFound("Task not found.");
            }

            if (task.UserId != userId)
            {
                return BadRequest("This task does not belong to you.");
            }

            var response = new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                FromDate = task.FromDate,
                ToDate = task.ToDate,
                StatusId = task.StatusId,
                StatusName = task.Status.Name,
                UserId = task.UserId
            };

            return Ok(response);
        }


        [HttpPost("Add")]
        public IActionResult Add(AddTaskDto dto)
        {
            long userId = GetCurrentUserId();

            if (dto.FromDate > dto.ToDate)
            {
                return BadRequest("FromDate must be before or equal to ToDate.");
            }

            bool validStatus = _context.Lookups.Any(l =>
                l.Id == dto.StatusId &&
                l.MajorCode == 1 &&
                l.MinorCode >= 1 &&
                l.MinorCode <= 4);

            if (!validStatus)
            {
                return BadRequest("Invalid task status.");
            }

            var task = new Task
            {
                Title = dto.Title,
                Description = dto.Description,
                FromDate = dto.FromDate!.Value,
                ToDate = dto.ToDate!.Value,
                StatusId = dto.StatusId,
                UserId = userId
            };

            _context.Tasks.Add(task);
            _context.SaveChanges();

            return Ok(new
            {
                Message = "Task added successfully.",
                Id = task.Id
            });
        }


        [HttpPut("Update")]
        public IActionResult Update(UpdateTaskDto dto)
        {
            long userId = GetCurrentUserId();

            var task = _context.Tasks
                .FirstOrDefault(t => t.Id == dto.Id);

            if (task == null)
            {
                return NotFound("Task not found.");
            }

            if (task.UserId != userId)
            {
                return BadRequest("This task does not belong to you.");
            }

            if (dto.FromDate > dto.ToDate)
            {
                return BadRequest("FromDate must be before or equal to ToDate.");
            }

            bool validStatus = _context.Lookups.Any(l =>
                l.Id == dto.StatusId &&
                l.MajorCode == 1 &&
                l.MinorCode >= 1 &&
                l.MinorCode <= 4);

            if (!validStatus)
            {
                return BadRequest("Invalid task status.");
            }

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.FromDate = dto.FromDate!.Value;
            task.ToDate = dto.ToDate!.Value;
            task.StatusId = dto.StatusId;

            _context.SaveChanges();

            return Ok("Task updated successfully.");
        }


        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(long id)
        {
            long userId = GetCurrentUserId();

            var task = _context.Tasks
                .FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return NotFound("Task not found.");
            }

            if (task.UserId != userId)
            {
                return BadRequest("This task does not belong to you.");
            }

            _context.Tasks.Remove(task);
            _context.SaveChanges();

            return Ok("Task deleted successfully.");
        }
    }
}