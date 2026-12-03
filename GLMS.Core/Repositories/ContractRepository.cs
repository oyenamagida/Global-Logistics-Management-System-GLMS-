using GLMS.Core.Data;
using GLMS.Core.Interfaces;
using GLMS.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Repositories
{
    public class ContractRepository : Repository<Contract>, IContractRepository
    {
            public ContractRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Contract>> GetByClientUserIdAsync(string userId) =>
            await _context.Contracts
            .Include(c => c.Client)
            .Where(c => c.Client.UserId == userId)
            .ToListAsync();

            public async Task<IEnumerable<Contract>> GetByStatusAsync(ContractStatus status) =>
                await _context.Contracts
                    .Include(c => c.Client)
                    .Where(c => c.Status == status)
                    .ToListAsync();

            public async Task<IEnumerable<Contract>> GetByDateRangeAsync(DateTime start, DateTime end) =>
                await _context.Contracts
                    .Include(c => c.Client)
                    .Where(c => c.StartDate >= start && c.EndDate <= end)
                    .ToListAsync();

            public async Task<IEnumerable<Contract>> GetWithClientAsync() =>
                await _context.Contracts
                    .Include(c => c.Client)
                    .ToListAsync();

            public async Task<Contract?> GetWithDetailsAsync(int contractId) =>
                await _context.Contracts
                    .Include(c => c.Client)
                    .Include(c => c.ServiceRequests)
                    .FirstOrDefaultAsync(c => c.ContractId == contractId);

        }
}
