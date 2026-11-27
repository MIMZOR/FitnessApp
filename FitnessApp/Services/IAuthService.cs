using FitnessApp.Data;
using FitnessApp.Models;
using FitnessApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services
{
    public interface IAuthService
    {
        User? Login(string login, string password);
        bool Register(string login, string firstName, string password);
    }

    public class AuthService : IAuthService
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public AuthService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

        public User? Login(string login, string password)
        {
            using var context = _factory.CreateDbContext();
            var hash = PasswordHasher.ComputeSha256Hash(password);
            return context.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == hash);
        }

        public bool Register(string login, string firstName, string password)
        {
            using var context = _factory.CreateDbContext();
            if (context.Users.Any(u => u.Login == login)) return false;

            context.Users.Add(new User
            {
                Login = login,
                FirstName = firstName,
                PasswordHash = PasswordHasher.ComputeSha256Hash(password)
            });
            context.SaveChanges();
            return true;
        }
    }
}