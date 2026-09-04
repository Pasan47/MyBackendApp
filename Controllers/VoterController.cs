using Microsoft.AspNetCore.Authorization;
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

        private readonly IPdfService _pdfService;
        public VoterController(Ivoterservice voterService , IPdfService pdfService)
        {
            _voterService = voterService;
            _pdfService = pdfService;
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

        [HttpPost]
        public async Task<ActionResult<VoterDTO>> CreateVoter(CreateVoterDTO createVoterDto)
         {
             var createdVoter = await _voterService.CreateVoterAsync(createVoterDto);
             return CreatedAtAction(nameof(GetVoter), new { id = createdVoter.Id }, createdVoter);
         }

        [HttpGet("download")]
        public async Task<ActionResult> DownloadVotersListPdf()
        {
            var voterDto = await _voterService.GetAllVotersAsync();
            var fileContent = voterDto is not null ? await _pdfService.GenerateVoterPdf(voterDto) : null;
            return File(fileContent, "application/pdf", "voters.pdf");
        }


    }
}
