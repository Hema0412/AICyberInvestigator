using AICyberInvestigator.Application.Interfaces;
using AICyberInvestigator.Domain.Entities;
using AICyberInvestigator.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AICyberInvestigator.Infrastructure.Repositories
{
    public class IncidentRepository : IIncidentRepository
    {
        private readonly AppDbContext _context;

        public IncidentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Incident>> GetAllAsync()
        {
            return await _context.Incidents.ToListAsync();
        }

        public async Task<Incident?> GetByIdAsync(int id)
        {
            return await _context.Incidents.FindAsync(id);
        }

        public async Task AddAsync(Incident incident)
        {
            await _context.Incidents.AddAsync(incident);
            await _context.SaveChangesAsync();
        }
    }
}
