using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт хранилища состояния текущего пользователя.
    /// </summary>
    public interface ISession
    {
        User? CurrentUser { get; set; }
    }
}