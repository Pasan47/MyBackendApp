namespace MyBackendApp.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string EntityName { get; set; }
        public string Action { get; set; } // Insert, Update, Delete
        public string Changes { get; set; } // JSON serialized changes
        public DateTime Timestamp { get; set; }
    }
}
