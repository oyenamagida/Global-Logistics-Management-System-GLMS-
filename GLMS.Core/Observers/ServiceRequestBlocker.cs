using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Observers
{
    public class ServiceRequestBlocker : IContractObserver
    {
        public Task OnStatusChangedAsync(Contract contract, ContractStatus oldStatus,
            ContractStatus newStatus)
        {
            // note to self, observer's logic is enfoced at the validation layer
            // when a ServceRequest creation is attempted.
            // Logging theblock event here for audit purposes.
            Console.WriteLine($"[ServiceRequestBlocker] Contract {contract.ContractId} " +
                $"changed from {oldStatus} to {newStatus}. " +
                $"Service requests are {(newStatus == ContractStatus.Active ? "allowed" : "blocked")}.");

            return Task.CompletedTask;
        }
    }
}
