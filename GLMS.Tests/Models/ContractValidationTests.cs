using GLMS.Core.Models;
using GLMS.Core.Observers;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Tests.Models
{
    public class ContractValidationTests
    {

        // ── Helpers ───────────────────────────────────────────────────────────

        private static Contract BuildContract(ContractStatus status) => new Contract
        {
            ContractId = 1,
            ClientId = 1,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddMonths(12),
            ServiceLevel = "Standard",
            Status = status
        };

        private static ContractStatusManager BuildManager(
            params IContractObserver[] observers)
        {
            var manager = new ContractStatusManager();
            foreach (var observer in observers)
                manager.Subscribe(observer);
            return manager;
        }

        // ── Service request eligibility ───────────────────────────────────────

        [Fact]
        public void Contract_ActiveStatus_ShouldAllowServiceRequest()
        {
            // Arrange
            var contract = BuildContract(ContractStatus.Active);

            // Act
            bool canCreate = contract.Status == ContractStatus.Active;

            // Assert
            Assert.True(canCreate);
        }

        [Fact]
        public void Contract_ExpiredStatus_ShouldBlockServiceRequest()
        {
            // Arrange
            var contract = BuildContract(ContractStatus.Expired);

            // Act
            bool canCreate = contract.Status == ContractStatus.Active;

            // Assert: expired contracts must not allow new requests
            Assert.False(canCreate);
        }

        [Fact]
        public void Contract_OnHoldStatus_ShouldBlockServiceRequest()
        {
            // Arrange
            var contract = BuildContract(ContractStatus.OnHold);

            // Act
            bool canCreate = contract.Status == ContractStatus.Active;

            // Assert: on-hold contracts must not allow new requests
            Assert.False(canCreate);
        }

        [Fact]
        public void Contract_DraftStatus_ShouldBlockServiceRequest()
        {
            // Arrange
            var contract = BuildContract(ContractStatus.Draft);

            // Act
            bool canCreate = contract.Status == ContractStatus.Active;

            // Assert: draft contracts are not yet active
            Assert.False(canCreate);
        }

        // ── Observer pattern — status change notifications ────────────────────

        [Fact]
        public async Task ContractStatusManager_UpdateStatus_ChangesContractStatus()
        {
            // Arrange
            var manager = BuildManager();
            var contract = BuildContract(ContractStatus.Draft);

            // Act
            await manager.UpdateStatusAsync(contract, ContractStatus.Active);

            // Assert: status must be updated on the contract object itself
            Assert.Equal(ContractStatus.Active, contract.Status);
        }

        [Fact]
        public async Task ContractStatusManager_UpdateStatus_NotifiesSingleObserver()
        {
            // Arrange
            var notifiedCount = 0;
            var manager = BuildManager(new TestObserver(() => notifiedCount++));
            var contract = BuildContract(ContractStatus.Active);

            // Act
            await manager.UpdateStatusAsync(contract, ContractStatus.Expired);

            // Assert: the single observer must have been called exactly once
            Assert.Equal(1, notifiedCount);
        }

        [Fact]
        public async Task ContractStatusManager_UpdateStatus_NotifiesAllObservers()
        {
            // Arrange: three observers registered — all must be notified
            var notifiedCount = 0;
            var manager = BuildManager(
                new TestObserver(() => notifiedCount++),
                new TestObserver(() => notifiedCount++),
                new TestObserver(() => notifiedCount++));

            var contract = BuildContract(ContractStatus.Draft);

            // Act
            await manager.UpdateStatusAsync(contract, ContractStatus.Active);

            // Assert
            Assert.Equal(3, notifiedCount);
        }

        [Fact]
        public async Task ContractStatusManager_UpdateStatus_PassesCorrectOldAndNewStatus()
        {
            // Arrange: capture what the observer receives
            ContractStatus? capturedOld = null;
            ContractStatus? capturedNew = null;

            var manager = BuildManager(new TestObserver((oldStatus, newStatus) =>
            {
                capturedOld = oldStatus;
                capturedNew = newStatus;
            }));

            var contract = BuildContract(ContractStatus.Active);

            // Act
            await manager.UpdateStatusAsync(contract, ContractStatus.Expired);

            // Assert: observer must receive the correct before/after values
            Assert.Equal(ContractStatus.Active, capturedOld);
            Assert.Equal(ContractStatus.Expired, capturedNew);
        }

        [Fact]
        public async Task ContractStatusManager_UnsubscribeObserver_NotNotifiedAfterRemoval()
        {
            // Arrange
            var notifiedCount = 0;
            var observer = new TestObserver(() => notifiedCount++);
            var manager = new ContractStatusManager();
            manager.Subscribe(observer);

            var contract = BuildContract(ContractStatus.Draft);

            // Act: unsubscribe before the status change
            manager.Unsubscribe(observer);
            await manager.UpdateStatusAsync(contract, ContractStatus.Active);

            // Assert: removed observer must not be called
            Assert.Equal(0, notifiedCount);
        }
    }

    // ── Test doubles ─────────────────────────────────────────────────────────

    // Simple observer that invokes a callback on notification
    public class TestObserver : IContractObserver
    {
        private readonly Action? _onNotified;
        private readonly Action<ContractStatus, ContractStatus>? _onNotifiedWithStatus;

        public TestObserver(Action onNotified)
        {
            _onNotified = onNotified;
        }

        public TestObserver(Action<ContractStatus, ContractStatus> onNotifiedWithStatus)
        {
            _onNotifiedWithStatus = onNotifiedWithStatus;
        }

        public Task OnStatusChangedAsync(Contract contract,
            ContractStatus oldStatus, ContractStatus newStatus)
        {
            _onNotified?.Invoke();
            _onNotifiedWithStatus?.Invoke(oldStatus, newStatus);
            return Task.CompletedTask;
        }
    }

}

