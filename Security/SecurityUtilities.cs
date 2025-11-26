using System;
using System.Text.RegularExpressions;
namespace BloodConnectJordan.Security
{
    public static class SecurityUtilities
    {
        private static readonly Regex EmailRegex =
        new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
        public static string Sanitize(string input) => input?.Trim() ?? string.Empty;
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var normalized = email.Trim().ToLowerInvariant();
            return EmailRegex.IsMatch(normalized);
        }
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            var normalized = name.Trim();
            return normalized.Length >= 2;
        }
        public static string? NormalizeEmail(string email) =>
        string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        public static string? NormalizeName(string name) =>
        string.IsNullOrWhiteSpace(name) ? null : name.Trim();
    }
}