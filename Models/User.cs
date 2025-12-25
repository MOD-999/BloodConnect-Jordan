using System;
using System.Text.RegularExpressions;
namespace BloodConnectJordan.Models
{
    public sealed class User
    {
        private static readonly Regex EmailRegex =
        new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled |
       RegexOptions.CultureInvariant);
        public int UserId { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string Name { get; private set; }
        public string Role { get; private set; }
        public int Age { get; private set; }
        public string BloodType { get; private set; }
        public string Phone { get; private set; }
        public string City { get; private set; }
        
        public User(int userId, string email, string passwordHash, string name, string role, 
                    int age = 0, string bloodType = "", string phone = "", string city = "")
        {
            if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
            ValidateEmail(email);
            ValidateName(name);
            ValidateRole(role);
            PasswordHash = string.IsNullOrWhiteSpace(passwordHash)
            ? throw new ArgumentException("Password hash cannot be empty.",
           nameof(passwordHash))
            : passwordHash.Trim();
            UserId = userId;
            Email = NormalizeEmail(email);
            Name = name.Trim();
            Role = role.Trim();
            Age = age;
            BloodType = bloodType?.Trim() ?? "";
            Phone = phone?.Trim() ?? "";
            City = city?.Trim() ?? "";
        }
        public void UpdateEmail(string newEmail)
        {
            ValidateEmail(newEmail);
            Email = NormalizeEmail(newEmail);
        }
        public void UpdateName(string newName)
        {
            ValidateName(newName);
            Name = newName.Trim();
        }
        public void UpdatePasswordHash(string newHash)
        {
            if (string.IsNullOrWhiteSpace(newHash))
                throw new ArgumentException("Password hash cannot be empty.",
    nameof(newHash));
            PasswordHash = newHash.Trim();
        }
        public void UpdateRole(string newRole)
        {
            ValidateRole(newRole);
            Role = newRole.Trim();
        }
        
        public void UpdateDonorInfo(int age, string bloodType, string phone, string city)
        {
            Age = age;
            BloodType = bloodType?.Trim() ?? "";
            Phone = phone?.Trim() ?? "";
            City = city?.Trim() ?? "";
        }
        
        private static void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !EmailRegex.IsMatch(email.Trim()))
                throw new ArgumentException("Invalid email format.", nameof(email));
        }
        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));
        }

        private static void ValidateRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("Role cannot be empty.", nameof(role));
            var normalized = role.Trim();
            if (!string.Equals(normalized, "Admin", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(normalized, "User", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Role must be 'Admin' or 'User'.", nameof(role));
            }
        }
        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
    }
}