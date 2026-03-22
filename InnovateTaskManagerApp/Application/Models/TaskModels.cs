namespace InnovateTaskManagerApp.Application.Models
{
    public class CreateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? PriorityId { get; set; }
        public int? ProcessId { get; set; }
        public int? AssignedToUserId { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class UpdateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Status { get; set; }
        public int? PriorityId { get; set; }
        public int? ProcessId { get; set; }
        public int? AssignedToUserId { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class TaskResponse
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;

        public int? PriorityId { get; set; }
        public string? PriorityName { get; set; }

        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        public int AssignedToUserId { get; set; }
        public string AssignedToUserName { get; set; } = string.Empty;

        public int CreatedByUserId { get; set; }
        public string CreatedByUserName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }

        public override string ToString()
        {
            return $"{Title} [{Status}]";
        }
    }
}