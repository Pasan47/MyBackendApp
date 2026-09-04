namespace MyBackendApp.Models
{
    public class Voter
    {
        public int Id { get; set; } // This will be your primary key
        public string FullName { get; set; }
        public string Email { get; set; }

        public string? District { get; set; }
        public DateTime CreatedAt { get; internal set; }
    }
}
