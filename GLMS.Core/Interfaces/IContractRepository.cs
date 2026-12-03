using System;
using System.Collections.Generic;
using System.Text;
using GLMS.Core.Models;


namespace GLMS.Core.Interfaces
{
    public interface IContractRepository: IRepository<Contract>
    {

        Task<IEnumerable<Contract>> GetByStatusAsync(ContractStatus status);
        Task<IEnumerable<Contract>> GetByDateRangeAsync(DateTime start, DateTime end);
        Task<IEnumerable<Contract>> GetWithClientAsync();
        Task<IEnumerable<Contract>> GetByClientUserIdAsync(string userId);
        Task<Contract?> GetWithDetailsAsync(int contractId);

    }
}
