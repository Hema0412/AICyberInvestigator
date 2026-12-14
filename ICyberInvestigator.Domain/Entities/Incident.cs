using AICyberInvestigator.Domain.Enums;

namespace AICyberInvestigator.Domain.Entities
{
    public class Incident
    {
        public int Id { get; set; }

        public string TicketNumber { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string ErrorCode { get; set; } = string.Empty;

        public IncidentType IncidentType { get; set; }

        public DateTimeOffset OccurredAt { get; set; }

        public IncidentStatus Status { get; set; }
    }
}
