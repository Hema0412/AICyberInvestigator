using AICyberInvestigator.Application.DTOs;
using AICyberInvestigator.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AICyberInvestigator.Api.Controllers
{
    [ApiController]
    [Route("incidents")]
    public class IncidentsController : ControllerBase
    {
        private readonly IncidentService _incidentService;

        public IncidentsController(IncidentService incidentService)
        {
            _incidentService = incidentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<IncidentDto>>> GetAllIncidentsAsync()
        {
            var incidents = await _incidentService.GetAllIncidentsAsync();

            return Ok(incidents);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<IncidentDto>> GetIncidentByIdAsync(int id)
        {
            var incident = await _incidentService.GetIncidentByIdAsync(id);

            return incident is null ? NotFound() : Ok(incident);
        }
    }
}
