using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Observers
{
    public interface IContractObserver
    {

        Task OnStatusChangedAsync(Contract contract, ContractStatus oldStatus,
           ContractStatus newStatus);

    }
}
