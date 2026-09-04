using MyBackendApp.Dto;

namespace MyBackendApp.Services
{
    public interface IPdfService
    {
       Task<byte[]> GenerateVoterPdf(IEnumerable<VoterDTO> voters);
    }
}
