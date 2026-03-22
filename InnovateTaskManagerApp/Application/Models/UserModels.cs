namespace InnovateTaskManagerApp.Application.Models
{
    public class UserLookupResponse
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public override string ToString()
        {
            return UserName;
        }
    }
}