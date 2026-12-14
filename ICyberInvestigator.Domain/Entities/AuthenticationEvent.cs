using AICyberInvestigator.Domain.Enums;

namespace AICyberInvestigator.Domain.Entities
{
    public class AuthenticationEvent
    {
        public Guid Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string SourceIpAddress { get; set; } = string.Empty;

        public AuthenticationEventType EventType { get; set; }

        public string? ErrorCode { get; set; }

        public DateTimeOffset EventTimestamp { get; set; }

        public bool AuthenticationSucceeded { get; set; }
    }
}
