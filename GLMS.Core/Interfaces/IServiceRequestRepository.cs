using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Interfaces
{
    public interface IServiceRequestRepository : IRepository<ServiceRequest>
    {

        Task<IEnumerable<ServiceRequest>> GetByContractIdAsync(int contractId);


    }
}
