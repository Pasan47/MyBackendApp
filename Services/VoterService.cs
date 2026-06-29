using Microsoft.EntityFrameworkCore;
using MyBackendApp.Dto;
using MyBackendApp.Models;

namespace MyBackendApp.Services
{
    public class VoterService : Ivoterservice
    {
        private readonly AppDbContext _context;

        public VoterService(AppDbContext context) => _context = context;

        // Mapping helper: Reuse this in Get methods
        private static VoterDTO MapToDto(Voter v) => new VoterDTO
        {
            //Id = v.Id,
            Name = v.FullName,
            CreatedAt = v.CreatedAt // Added this to DTO
        };

        public async Task<IEnumerable<VoterDTO>> GetAllVotersAsync()
        {
            return await _context.Voters
                .Select(v => MapToDto(v))
                .ToListAsync();
        }

        public async Task<VoterDTO?> GetVoterByIdAsync(int id)
        {
            var voter = await _context.Voters.FindAsync(id);
            return voter == null ? null : MapToDto(voter);
        }

        public async Task<VoterDTO> CreateVoterAsync(VoterDTO voterDto)
        {
            var voter = new Voter { FullName = voterDto.Name };

            // The DbContext override will automatically set CreatedAt
            _context.Voters.Add(voter);
            await _context.SaveChangesAsync();

            //voterDto.Id = voter.Id;
            voterDto.CreatedAt = voter.CreatedAt;
            return voterDto;
        }

        public async Task<bool> UpdateVoterAsync(int id, VoterDTO voterDto)
        {
            var existingVoter = await _context.Voters.FindAsync(id);
            if (existingVoter == null) return false;

            existingVoter.FullName = voterDto.Name;

            // DbContext will detect change and set UpdatedAt automatically
            await _context.SaveChangesAsync();
            return true;
        }

        
    }
}