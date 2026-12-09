using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    public interface ISession
    {
        User? CurrentUser { get; set; }
    }
}