namespace MyBackendApp.Dto
{
    public class VoterDTO
    {
        public int Id {  get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        public DateTime CreatedAt { get; set; } // So the API returns this
        public DateTime? UpdatedAt { get; set; }
    }
}
