using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Observers
{
    public class ContractExpiryNotifier : IContractObserver
    {
        public Task OnStatusChangedAsync(Contract contract, ContractStatus oldStatus,
            ContractStatus newStatus)
        {
            if (newStatus == ContractStatus.Expired)
            {
                // In production this would send an email
                // For now we log the notification
                Console.WriteLine($"[ContractExpiryNotifier] ALERT: Contract " +
                    $"{contract.ContractId} for Client {contract.ClientId} " +
                    $"has expired. Logistics manager notified.");
            }

            return Task.CompletedTask;
        }
    }
}
