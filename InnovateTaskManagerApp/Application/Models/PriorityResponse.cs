namespace InnovateTaskManagerApp.Application.Models
{
    public class PriorityResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Level})";
        }
    }
}