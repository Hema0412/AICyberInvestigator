using AICyberInvestigator.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AICyberInvestigator.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Incident> Incidents => Set<Incident>();

        public DbSet<AuthenticationEvent> AuthenticationEvents => Set<AuthenticationEvent>();
    }
}
