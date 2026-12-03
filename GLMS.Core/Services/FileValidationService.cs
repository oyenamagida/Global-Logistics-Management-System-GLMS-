using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Services
{
    public class FileValidationService
    {

        private readonly string[] _allowedExtensions = { ".pdf" };

        public bool IsValidFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return _allowedExtensions.Contains(extension);
        }

        public string GetValidationError(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "No file provided.";

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                return $"File type '{extension}' is not allowed. Only PDF files are accepted.";

            return string.Empty;
        }
    }

}
