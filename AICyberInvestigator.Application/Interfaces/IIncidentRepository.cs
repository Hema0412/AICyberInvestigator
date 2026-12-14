using System;
using System.Collections.Generic;
using System.Text;
using AICyberInvestigator.Domain.Entities;

namespace AICyberInvestigator.Application.Interfaces
{
    public interface IIncidentRepository
    {
       
        Task<List<Incident>> GetAllAsync();

        Task<Incident?> GetByIdAsync(int id);

        Task AddAsync(Incident incident);




    }
}
