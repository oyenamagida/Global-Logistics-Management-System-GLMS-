using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Observers
{
    public class ContractStatusManager
    {

        private readonly List<IContractObserver> _observers = new();

        public void Subscribe(IContractObserver observer) =>
            _observers.Add(observer);

        public void Unsubscribe(IContractObserver observer) =>
            _observers.Remove(observer);

        public async Task UpdateStatusAsync(Contract contract, ContractStatus newStatus)
        {
            var oldStatus = contract.Status;
            contract.Status = newStatus;

            foreach (var observer in _observers)
            {
                await observer.OnStatusChangedAsync(contract, oldStatus, newStatus);
            }
        }

    }
}
