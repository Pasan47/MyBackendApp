using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackendApp.Dto;
using MyBackendApp.Models;
using MyBackendApp.Services;

namespace MyBackendApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoterController : ControllerBase
    {
        private readonly Ivoterservice _voterService;

        public VoterController(Ivoterservice voterService)
        {
            _voterService = voterService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VoterDTO>>> GetVoters()
            => Ok(await _voterService.GetAllVotersAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<VoterDTO>> GetVoter(int id)
        {
            var voterDto = await _voterService.GetVoterByIdAsync(id);
            return voterDto is null ? NotFound() : Ok(voterDto);
        }

        /*[HttpPost]
        public async Task<ActionResult<VoterDTO>> CreateVoter(VoterDTO voterDto)
         {
             var createdVoter = await _voterService.CreateVoterAsync(voterDto);
             return CreatedAtAction(nameof(GetVoter), new { id = createdVoter.Id }, createdVoter);
         }*/
    
       
    }
}
