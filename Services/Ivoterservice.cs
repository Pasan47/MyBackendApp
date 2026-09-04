using MyBackendApp.Dto;

namespace MyBackendApp.Services
{
    public interface Ivoterservice
    {
        Task<IEnumerable<VoterDTO>> GetAllVotersAsync();
        Task<VoterDTO?> GetVoterByIdAsync(int id);
        Task<VoterDTO> CreateVoterAsync(CreateVoterDTO createVoterDto);

        Task<bool> UpdateVoterAsync(int id, VoterDTO voterDto);

        Task<IEnumerable<VoterDTO>> GetPublicVoterDataForTimePeriodAsync(DateTime startDate, DateTime endDate);

        Task UpdateVoterPessimisticAsync(int voterId);
    }
}
