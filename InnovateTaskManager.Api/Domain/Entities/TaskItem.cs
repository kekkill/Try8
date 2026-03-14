using Api.Domain.Enums;

namespace Api.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }

        public int OwnerUserId { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public TaskItemStatus Status { get; set; } = TaskItemStatus.New;

        public int? PriorityId { get; set; }

        public PriorityItem? Priority { get; set; }

        public int? ProcessId { get; set; }

        public ProcessItem? Process { get; set; }
    }
}