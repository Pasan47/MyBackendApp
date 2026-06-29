namespace MyBackendApp.Dto
{
    public class VoterDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }

        public DateTime CreatedAt { get; set; } // So the API returns this
        public DateTime? UpdatedAt { get; set; }
    }
}
