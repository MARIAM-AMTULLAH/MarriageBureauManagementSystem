using System;
using System.Text.RegularExpressions;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Input rules in one place. Each method returns an error message,
    /// or null when the input is valid. No database or UI code here,
    /// so these rules are easy to unit test.
    /// </summary>
    public static class Validator
    {
        public const int MinimumAge = 18;

        public static string Registration(string fullName, string username, string password,
            string confirmPassword, string gender, DateTime dateOfBirth, string city,
            string phone, string email)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "Please enter your full name.";
            if (fullName.Trim().Length > 100) return "Full name cannot be longer than 100 characters.";

            string usernameError = Username(username);
            if (usernameError != null) return usernameError;

            string passwordError = Password(password);
            if (passwordError != null) return passwordError;
            if (password != confirmPassword) return "Passwords do not match.";

            if (gender != "Male" && gender != "Female") return "Please select your gender.";

            string ageError = Age(dateOfBirth, DateTime.Today);
            if (ageError != null) return ageError;

            if (string.IsNullOrWhiteSpace(city)) return "Please select your city.";

            string contactError = Contact(phone, email);
            if (contactError != null) return contactError;

            return null;
        }

        public static string Username(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return "Please choose a username.";
            if (!Regex.IsMatch(username.Trim(), @"^[A-Za-z0-9_]{4,30}$"))
                return "Username must be 4-30 characters: letters, numbers or _ only.";
            return null;
        }

        public static string Password(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return "Password must be at least 8 characters.";
            if (!Regex.IsMatch(password, @"[A-Za-z]") || !Regex.IsMatch(password, @"\d"))
                return "Password must contain at least one letter and one number.";
            return null;
        }

        public static string Age(DateTime dateOfBirth, DateTime today)
        {
            if (dateOfBirth.Date > today.Date) return "Date of birth cannot be in the future.";
            if (Person.CalculateAge(dateOfBirth, today) < MinimumAge)
                return "You must be at least " + MinimumAge + " years old to register.";
            return null;
        }

        public static string Contact(string phone, string email)
        {
            // Pakistani mobile number: 03XXXXXXXXX (11 digits)
            if (string.IsNullOrWhiteSpace(phone) || !Regex.IsMatch(phone.Trim(), @"^03\d{9}$"))
                return "Phone must be a mobile number like 03001234567.";

            if (!string.IsNullOrWhiteSpace(email) &&
                !Regex.IsMatch(email.Trim(), @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                return "Please enter a valid email address, or leave it empty.";

            return null;
        }

        public static string AgeRange(int minAge, int maxAge)
        {
            if (minAge < MinimumAge) return "Minimum age is " + MinimumAge + ".";
            if (maxAge < minAge) return "'Age to' must be greater than or equal to 'Age from'.";
            return null;
        }
    }
}
