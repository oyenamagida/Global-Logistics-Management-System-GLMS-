using GLMS.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Tests.Services
{
    public class FileValidationServiceTests
    {

        // ── Helpers ───────────────────────────────────────────────────────────

        private static FileValidationService Build() => new FileValidationService();

        // ── IsValidFile ───────────────────────────────────────────────────────

        [Fact]
        public void IsValidFile_PdfFile_ReturnsTrue()
        {
            // Arrange
            var service = Build();
            var fileName = "signed_agreement.pdf";

            // Act
            var result = service.IsValidFile(fileName);

            // Assert: PDF is the only accepted format
            Assert.True(result);
        }

        [Fact]
        public void IsValidFile_ExeFile_ReturnsFalse()
        {
            // Arrange: executable files must always be rejected
            var service = Build();
            var fileName = "malicious_file.exe";

            // Act
            var result = service.IsValidFile(fileName);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsValidFile_WordDocFile_ReturnsFalse()
        {
            // Arrange
            var service = Build();
            var fileName = "contract.docx";

            // Act
            var result = service.IsValidFile(fileName);

            // Assert: only PDF is allowed, not Word documents
            Assert.False(result);
        }

        [Fact]
        public void IsValidFile_ImageFile_ReturnsFalse()
        {
            // Arrange
            var service = Build();
            var fileName = "scan.jpg";

            // Act
            var result = service.IsValidFile(fileName);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsValidFile_NullFileName_ReturnsFalse()
        {
            // Arrange
            var service = Build();

            // Act
            var result = service.IsValidFile(null!);

            // Assert: null input must not throw — return false gracefully
            Assert.False(result);
        }

        [Fact]
        public void IsValidFile_EmptyFileName_ReturnsFalse()
        {
            // Arrange
            var service = Build();

            // Act
            var result = service.IsValidFile(string.Empty);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsValidFile_UppercasePdfExtension_ReturnsTrue()
        {
            // Arrange: file extensions should be case-insensitive
            var service = Build();
            var fileName = "AGREEMENT.PDF";

            // Act
            var result = service.IsValidFile(fileName);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsValidFile_MixedCasePdfExtension_ReturnsTrue()
        {
            // Arrange
            var service = Build();
            var fileName = "contract.Pdf";

            // Act
            var result = service.IsValidFile(fileName);

            // Assert
            Assert.True(result);
        }

        // ── GetValidationError ────────────────────────────────────────────────

        [Fact]
        public void GetValidationError_ExeFile_ReturnsErrorMessageContainingExtension()
        {
            // Arrange
            var service = Build();
            var fileName = "virus.exe";

            // Act
            var result = service.GetValidationError(fileName);

            // Assert: error message must reference the offending extension
            Assert.Contains(".exe", result);
            Assert.NotEmpty(result);
        }

        [Fact]
        public void GetValidationError_ValidPdfFile_ReturnsEmptyString()
        {
            // Arrange
            var service = Build();
            var fileName = "contract.pdf";

            // Act
            var result = service.GetValidationError(fileName);

            // Assert: no error for valid files
            Assert.Empty(result);
        }

        [Fact]
        public void GetValidationError_NullFileName_ReturnsErrorMessage()
        {
            // Arrange
            var service = Build();

            // Act
            var result = service.GetValidationError(null!);

            // Assert: null input must return a meaningful error, not throw
            Assert.NotEmpty(result);
        }
    }

}

