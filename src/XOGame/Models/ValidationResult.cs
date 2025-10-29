using System;

namespace XOGame.Models
{
    /// <summary>
    /// Represents the result of move validation
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

        public ValidationResult()
        {
            IsValid = false;
            ErrorMessage = string.Empty;
        }

        public ValidationResult(bool isValid, string errorMessage = "")
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
        }
    }
}
