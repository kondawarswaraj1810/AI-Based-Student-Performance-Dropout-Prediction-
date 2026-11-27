using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using StudentPredictionSystem.Models;

namespace StudentPredictionSystem.Services
{
    public class UserService : IUserService
    {
        private readonly ConcurrentDictionary<string, User> _usersByEmail = new(StringComparer.OrdinalIgnoreCase);
        private readonly ConcurrentDictionary<string, User> _usersById = new();

        public UserService()
        {
            SeedDefaultUsers();
        }

        private void SeedDefaultUsers()
        {
            // Seed 1: Faculty / Professor
            var professor = new User
            {
                Id = "usr-faculty-01",
                FullName = "Prof. Rajesh Sharma",
                Email = "prof.sharma@edupredict.ai",
                PasswordHash = HashPassword("Admin@123"),
                Role = "Faculty / Professor",
                Department = "Computer Science & Engineering",
                CreatedAt = DateTime.UtcNow.AddMonths(-3)
            };
            AddUserInternal(professor);

            // Seed 2: Academic Advisor
            var advisor = new User
            {
                Id = "usr-advisor-02",
                FullName = "Dr. Elena Vance",
                Email = "dr.vance@edupredict.ai",
                PasswordHash = HashPassword("Advisor@123"),
                Role = "Academic Advisor",
                Department = "Student Success & Retention",
                CreatedAt = DateTime.UtcNow.AddMonths(-2)
            };
            AddUserInternal(advisor);

            // Seed 3: Student
            var student = new User
            {
                Id = "usr-student-03",
                FullName = "Aarav Sharma",
                Email = "student.aarav@edupredict.ai",
                PasswordHash = HashPassword("Student@123"),
                Role = "Student",
                Department = "Computer Science & Engineering",
                CreatedAt = DateTime.UtcNow.AddMonths(-1)
            };
            AddUserInternal(student);
        }

        private void AddUserInternal(User user)
        {
            _usersByEmail[user.Email] = user;
            _usersById[user.Id] = user;
        }

        public User? Authenticate(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            if (_usersByEmail.TryGetValue(email.Trim(), out var user))
            {
                if (VerifyPassword(password, user.PasswordHash))
                {
                    return user;
                }
            }

            return null;
        }

        public bool Register(RegisterViewModel model, out string errorMessage, out User createdUser)
        {
            errorMessage = string.Empty;
            createdUser = null!;

            if (model == null)
            {
                errorMessage = "Invalid registration information.";
                return false;
            }

            var cleanEmail = model.Email.Trim();
            if (_usersByEmail.ContainsKey(cleanEmail))
            {
                errorMessage = $"An account with email '{cleanEmail}' is already registered. Please sign in instead.";
                return false;
            }

            var user = new User
            {
                Id = "usr-" + Guid.NewGuid().ToString("N")[..8],
                FullName = model.FullName.Trim(),
                Email = cleanEmail,
                Role = string.IsNullOrWhiteSpace(model.Role) ? "Student" : model.Role,
                Department = string.IsNullOrWhiteSpace(model.Department) ? "General Studies" : model.Department.Trim(),
                PasswordHash = HashPassword(model.Password),
                CreatedAt = DateTime.UtcNow
            };

            AddUserInternal(user);
            createdUser = user;
            return true;
        }

        public User? GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            _usersByEmail.TryGetValue(email.Trim(), out var user);
            return user;
        }

        public User? GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            _usersById.TryGetValue(id.Trim(), out var user);
            return user;
        }

        public List<User> GetAllUsers()
        {
            return _usersById.Values.OrderByDescending(u => u.CreatedAt).ToList();
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes("EduPredict_Salt_" + password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            var computed = HashPassword(password);
            return string.Equals(computed, storedHash, StringComparison.Ordinal);
        }
    }
}
