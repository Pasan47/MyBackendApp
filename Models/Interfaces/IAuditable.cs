namespace MyBackendApp.Models.Interfaces
{
    public interface IAuditable
    {
            DateTime CreatedAt { get; set; }
            DateTime? UpdatedAt { get; set; }
            string? UpdatedBy { get; set; } // Could also track who made the change
        
    }
}
