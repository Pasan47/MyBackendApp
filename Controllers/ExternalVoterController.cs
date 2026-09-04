using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBackendApp.Dto;
using MyBackendApp.Services;

namespace MyBackendApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "ExternalPartnerPolicy")]
    public class ExternalVoterController : ControllerBase
    {
        private readonly Ivoterservice  _voterService;

        public ExternalVoterController(Ivoterservice voterService)
        {
            _voterService = voterService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VoterDTO>>> GetVoters(DateTime startDate, DateTime endDate)
        {
            // Only return necessary DTOs, never your internal database entities
            var voters = await _voterService.GetPublicVoterDataForTimePeriodAsync(startDate, endDate);
            return Ok(voters);
        }
    }
}
