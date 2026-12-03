using System;
using System.Collections.Generic;
using System.Text;
using GLMS.Core.Services;


namespace GLMS.Tests.Services

{
    public class CurrencyServiceTests
    {

        // ── Helpers ───────────────────────────────────────────────────────────

        private static CurrencyService Build() => new CurrencyService();

        // ── ConvertUsdToZar ───────────────────────────────────────────────────

        [Fact]
        public void ConvertUsdToZar_ValidAmountAndRate_ReturnsCorrectResult()
        {
            // Arrange
            var service = Build();
            decimal usdAmount = 100m;
            decimal exchangeRate = 18.50m;

            // Act
            decimal result = service.ConvertUsdToZar(usdAmount, exchangeRate);

            // Assert
            Assert.Equal(1850.00m, result);
        }

        [Fact]
        public void ConvertUsdToZar_ZeroUsdAmount_ReturnsZero()
        {
            // Arrange
            var service = Build();
            decimal usdAmount = 0m;
            decimal exchangeRate = 18.50m;

            // Act
            decimal result = service.ConvertUsdToZar(usdAmount, exchangeRate);

            // Assert: zero input should always yield zero output
            Assert.Equal(0m, result);
        }

        [Fact]
        public void ConvertUsdToZar_NegativeUsdAmount_ThrowsArgumentException()
        {
            // Arrange
            var service = Build();
            decimal usdAmount = -50m;
            decimal exchangeRate = 18.50m;

            // Act & Assert: negative amounts are invalid
            Assert.Throws<ArgumentException>(() =>
                service.ConvertUsdToZar(usdAmount, exchangeRate));
        }

        [Fact]
        public void ConvertUsdToZar_ZeroExchangeRate_ThrowsArgumentException()
        {
            // Arrange
            var service = Build();
            decimal usdAmount = 100m;
            decimal exchangeRate = 0m;

            // Act & Assert: zero rate would cause division by zero or nonsense result
            Assert.Throws<ArgumentException>(() =>
                service.ConvertUsdToZar(usdAmount, exchangeRate));
        }

        [Fact]
        public void ConvertUsdToZar_NegativeExchangeRate_ThrowsArgumentException()
        {
            // Arrange
            var service = Build();
            decimal usdAmount = 100m;
            decimal exchangeRate = -5m;

            // Act & Assert: negative rates are logically invalid
            Assert.Throws<ArgumentException>(() =>
                service.ConvertUsdToZar(usdAmount, exchangeRate));
        }

        [Fact]
        public void ConvertUsdToZar_LargeAmount_ReturnsCorrectResult()
        {
            // Arrange: simulates the 50 000-contract acquisition surge scenario
            var service = Build();
            decimal usdAmount = 50000m;
            decimal exchangeRate = 18.50m;

            // Act
            decimal result = service.ConvertUsdToZar(usdAmount, exchangeRate);

            // Assert
            Assert.Equal(925000.00m, result);
        }

        [Fact]
        public void ConvertUsdToZar_DecimalPrecision_ReturnsCorrectResult()
        {
            // Arrange: verifies rounding is handled correctly
            var service = Build();
            decimal usdAmount = 1.99m;
            decimal exchangeRate = 18.50m;

            // Act
            decimal result = service.ConvertUsdToZar(usdAmount, exchangeRate);

            // Assert
            Assert.Equal(36.815m, result);
        }

    }
}
