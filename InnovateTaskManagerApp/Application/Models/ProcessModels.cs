using System;

namespace InnovateTaskManagerApp.Application.Models
{
    public class CreateProcessRequest
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }

    public class UpdateProcessRequest
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }

    public class ProcessResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}