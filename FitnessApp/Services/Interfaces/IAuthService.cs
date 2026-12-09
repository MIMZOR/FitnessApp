using FitnessApp.Converters;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services.Interfaces
{
    public interface IAuthService
    {
        User? Login(string login, string password);
        bool Register(string login, string firstName, string password);
    }
}