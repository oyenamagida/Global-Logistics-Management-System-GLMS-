using GLMS.Core.Data;
using GLMS.Core.Interfaces;
using GLMS.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Repositories
{
    public class ClientRepository : Repository<Client>, IClientRepository
    {
        public ClientRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Client>> GetWithContractsAsync() =>
            await _context.Clients
                .Include(c => c.Contracts)
                .ToListAsync();
    }
}
