using AICyberInvestigator.Application.DTOs;
using AICyberInvestigator.Application.Interfaces;

namespace AICyberInvestigator.Application.Services
{
    public class IncidentService
    {
        private readonly IIncidentRepository _incidentRepository;

        public IncidentService(IIncidentRepository incidentRepository)
        {
            _incidentRepository = incidentRepository;
        }

        public async Task<List<IncidentDto>> GetAllIncidentsAsync()
        {
            var incidents = await _incidentRepository.GetAllAsync();

            return incidents
                .Select(MapToDto)
                .ToList();
        }

        public async Task<IncidentDto?> GetIncidentByIdAsync(int id)
        {
            var incident = await _incidentRepository.GetByIdAsync(id);

            return incident is null ? null : MapToDto(incident);
        }

        private static IncidentDto MapToDto(Domain.Entities.Incident incident)
        {
            return new IncidentDto
            {
                Id = incident.Id,
                TicketNumber = incident.TicketNumber,
                UserId = incident.UserId,
                ErrorCode = incident.ErrorCode,
                IncidentType = incident.IncidentType.ToString(),
                OccurredAt = incident.OccurredAt,
                Status = incident.Status.ToString()
            };
        }
    }
}
