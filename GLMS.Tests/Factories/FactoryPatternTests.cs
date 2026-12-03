using GLMS.Core.Factories;
using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Tests.Factories
{
    public class FactoryPatternTests
    {

        // ── Helpers ───────────────────────────────────────────────────────────

        private static Contract CreateVia(string serviceLevel)
        {
            var factory = ContractFactoryResolver.Resolve(serviceLevel);
            return factory.CreateContract(
                clientId: 1,
                startDate: new DateTime(2026, 1, 1),
                endDate: new DateTime(2026, 6, 1),
                serviceLevel: serviceLevel);
        }

        // ── Factory resolver ──────────────────────────────────────────────────

        [Fact]
        public void Resolve_StandardServiceLevel_ReturnsStandardFactory()
        {
            // Arrange & Act
            var factory = ContractFactoryResolver.Resolve("standard");

            // Assert
            Assert.IsType<StandardContractFactory>(factory);
        }

        [Fact]
        public void Resolve_PremiumServiceLevel_ReturnsPremiumFactory()
        {
            // Arrange & Act
            var factory = ContractFactoryResolver.Resolve("premium");

            // Assert
            Assert.IsType<PremiumContractFactory>(factory);
        }

        [Fact]
        public void Resolve_EnterpriseServiceLevel_ReturnsEnterpriseFactory()
        {
            // Arrange & Act
            var factory = ContractFactoryResolver.Resolve("enterprise");

            // Assert
            Assert.IsType<EnterpriseContractFactory>(factory);
        }

        [Fact]
        public void Resolve_UnknownServiceLevel_ReturnsStandardFactory()
        {
            // Arrange & Act: unknown types should fall back to Standard
            var factory = ContractFactoryResolver.Resolve("unknown_level");

            // Assert
            Assert.IsType<StandardContractFactory>(factory);
        }

        // ── Contract creation rules ───────────────────────────────────────────

        [Fact]
        public void StandardFactory_CreatesContract_WithDraftStatus()
        {
            // Arrange & Act
            var contract = CreateVia("standard");

            // Assert: all new contracts start as Draft
            Assert.Equal(ContractStatus.Draft, contract.Status);
        }

        [Fact]
        public void StandardFactory_CreatesContract_WithCorrectServiceLevel()
        {
            // Arrange & Act
            var contract = CreateVia("standard");

            // Assert
            Assert.Equal("Standard", contract.ServiceLevel);
        }

        [Fact]
        public void PremiumFactory_ShortEndDate_EnforcesMinimumSixMonths()
        {
            // Arrange: end date is only 1 month away — less than the 6-month minimum
            var factory = new PremiumContractFactory();
            var startDate = new DateTime(2026, 1, 1);
            var shortEndDate = new DateTime(2026, 2, 1);

            // Act
            var contract = factory.CreateContract(1, startDate, shortEndDate, "Premium");

            // Assert: end date must be at least 6 months from start
            Assert.True(contract.EndDate >= startDate.AddMonths(6));
        }

        [Fact]
        public void EnterpriseFactory_ShortEndDate_EnforcesMinimumTwelveMonths()
        {
            // Arrange: end date is only 3 months away — less than the 12-month minimum
            var factory = new EnterpriseContractFactory();
            var startDate = new DateTime(2026, 1, 1);
            var shortEndDate = new DateTime(2026, 4, 1);

            // Act
            var contract = factory.CreateContract(1, startDate, shortEndDate, "Enterprise");

            // Assert: end date must be at least 12 months from start
            Assert.True(contract.EndDate >= startDate.AddMonths(12));
        }

        [Fact]
        public void EnterpriseFactory_LongEndDate_KeepsOriginalEndDate()
        {
            // Arrange: end date is already beyond the 12-month minimum
            var factory = new EnterpriseContractFactory();
            var startDate = new DateTime(2026, 1, 1);
            var longEndDate = new DateTime(2028, 1, 1);

            // Act
            var contract = factory.CreateContract(1, startDate, longEndDate, "Enterprise");

            // Assert: original end date must be preserved when it exceeds the minimum
            Assert.Equal(longEndDate, contract.EndDate);
        }

    }
}
