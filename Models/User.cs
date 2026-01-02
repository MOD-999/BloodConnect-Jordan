using System;
using System.Text.RegularExpressions;
namespace BloodConnectJordan.Models
{
    public sealed class User
    {
        private static readonly Regex EmailRegex =
        new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled |
       RegexOptions.CultureInvariant);
        public int UserId { get; set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string Name { get; private set; }
        public string Role { get; private set; }
        public int Age { get; private set; }
        public string BloodType { get; private set; }
        public string Phone { get; private set; }
        public string City { get; private set; }
        
        public User(string email, string passwordHash, string name, string role, 
                    int age = 0, string bloodType = "", string phone = "", string city = "")
        {
            ValidateEmail(email);
            ValidateName(name);
            ValidateRole(role);
            ValidatePasswordHash(passwordHash);
            ValidateAge(age);
            ValidateBloodType(bloodType);
            ValidatePhone(phone);
            ValidateCity(city);
            
            Email = NormalizeEmail(email);
            PasswordHash = passwordHash.Trim();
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
            ValidatePasswordHash(newHash);
            PasswordHash = newHash.Trim();
        }
        public void UpdateRole(string newRole)
        {
            ValidateRole(newRole);
            Role = newRole.Trim();
        }
        
        public void UpdateDonorInfo(int age, string bloodType, string phone, string city)
        {
            ValidateAge(age);
            ValidateBloodType(bloodType);
            ValidatePhone(phone);
            ValidateCity(city);
            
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
            if (name.Trim().Length < 2)
                throw new ArgumentException("Name must be at least 2 characters long.", nameof(name));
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
        
        private static void ValidatePasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash cannot be empty.", nameof(passwordHash));
        }
        
        private static void ValidateAge(int age)
        {
            if (age < 18 || age > 65)
                throw new ArgumentException("Age must be between 18 and 65.", nameof(age));
        }
        
        private static void ValidateBloodType(string bloodType)
        {
            if (string.IsNullOrWhiteSpace(bloodType))
                throw new ArgumentException("Blood type cannot be empty.", nameof(bloodType));
            
            var validBloodTypes = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            if (!validBloodTypes.Contains(bloodType.Trim()))
                throw new ArgumentException("Invalid blood type.", nameof(bloodType));
        }
        
        private static void ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Phone number cannot be empty.", nameof(phone));
        }
        
        private static void ValidateCity(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be empty.", nameof(city));
        }
        
        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
    }
}