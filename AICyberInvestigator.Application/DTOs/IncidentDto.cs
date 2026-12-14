using System;
using System.Collections.Generic;
using System.Text;

namespace AICyberInvestigator.Application.DTOs
{
    public  class IncidentDto
    {
        public int Id { get; set; }

        public string TicketNumber { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string ErrorCode { get; set; } = string.Empty;

        public string IncidentType { get; set; } = string.Empty;

        public DateTimeOffset OccurredAt { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
