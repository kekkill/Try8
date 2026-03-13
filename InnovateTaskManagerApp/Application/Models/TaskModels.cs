namespace InnovateTaskManagerApp.Application.Models
{
    public class CreateTaskRequest
    {
        public string Title { get; set; }

        public string? Description { get; set; }

        public int? PriorityId { get; set; }

        public CreateTaskRequest()
        {
            Title = string.Empty;
        }
    }

    public class UpdateTaskRequest
    {
        public string Title { get; set; }

        public string? Description { get; set; }

        public string? Status { get; set; }

        public int? PriorityId { get; set; }

        public UpdateTaskRequest()
        {
            Title = string.Empty;
        }
    }

    public class TaskResponse
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public string Status { get; set; }

        public int? PriorityId { get; set; }

        public string? PriorityName { get; set; }

        public TaskResponse()
        {
            Title = string.Empty;
            Status = string.Empty;
        }
    }
}