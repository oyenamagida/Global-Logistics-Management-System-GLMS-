using GLMS.Core.Data;
using GLMS.Core.Interfaces;
using GLMS.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Repositories
{
    public class ServiceRequestRepository : Repository<ServiceRequest>, IServiceRequestRepository
    {
        public ServiceRequestRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<ServiceRequest>> GetByContractIdAsync(int contractId) =>
            await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .Where(sr => sr.ContractId == contractId)
                .ToListAsync();
    }
}