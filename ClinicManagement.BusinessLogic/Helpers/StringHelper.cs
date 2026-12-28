using System.Diagnostics.CodeAnalysis;

namespace ClinicManagement.BusinessLogic.Helpers
{
    internal static class StringHelper
    {
        [return: NotNullIfNotNull(nameof(input))]
        public static string? NormalizeSpaces(this string? input)
        {
            return string.IsNullOrWhiteSpace(input) ?
                null :
                string.Join(" ", input.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }
    }

    internal static class ValidationHelper
    {
        public static string ValidateRequiredString(
            string? value,
            string fieldName,
            int maxLength,
            bool trimOnly = false)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} is required.");

            string cleaned = trimOnly ? value.Trim() : value.NormalizeSpaces();

            if (cleaned.Length > maxLength)
                throw new ArgumentException($"{fieldName} cannot exceed {maxLength} characters.");

            return cleaned;
        }

        public static string? ValidateOptionalString(
            string? value,
            string fieldName,
            int maxLength,
            bool trimOnly = false)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            string cleaned = trimOnly ? value.Trim() : value.NormalizeSpaces();

            if (cleaned.Length > maxLength)
                throw new ArgumentException($"{fieldName} cannot exceed {maxLength} characters.");

            return cleaned;
        }
    }
}