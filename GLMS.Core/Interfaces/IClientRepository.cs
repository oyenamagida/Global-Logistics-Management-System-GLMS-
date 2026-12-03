using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Interfaces
{
    public interface IClientRepository : IRepository<Client>
    {

        Task<IEnumerable<Client>> GetWithContractsAsync();
        


    }
}
