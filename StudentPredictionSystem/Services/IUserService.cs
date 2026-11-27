using System.Collections.Generic;
using StudentPredictionSystem.Models;

namespace StudentPredictionSystem.Services
{
    public interface IUserService
    {
        User? Authenticate(string email, string password);
        bool Register(RegisterViewModel model, out string errorMessage, out User createdUser);
        User? GetByEmail(string email);
        User? GetById(string id);
        List<User> GetAllUsers();
    }
}
