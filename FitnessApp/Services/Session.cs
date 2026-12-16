using FitnessApp.Models;
using FitnessApp.Services.Interfaces;

namespace FitnessApp.Services
{
    /// <summary>
    /// Хранит состояние текущего авторизованного пользователя в рамках приложения.
    /// </summary>
    public class Session : ISession
    {
        public User? CurrentUser { get; set; }
    }
}
