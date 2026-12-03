using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Observers
{
    public class AuditLogger : IContractObserver
    {
        public Task OnStatusChangedAsync(Contract contract, ContractStatus oldStatus,
            ContractStatus newStatus)
        {
            Console.WriteLine($"[AuditLogger] {DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
                $"Contract ID: {contract.ContractId} | " +
                $"Status Change: {oldStatus} → {newStatus}");

            return Task.CompletedTask;
        }
    }
}
