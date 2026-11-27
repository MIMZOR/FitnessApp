using FitnessApp.Models;

namespace FitnessApp.Services
{
    public interface ISession
    {
        User? CurrentUser { get; set; }
    }

    public class Session : ISession
    {
        public User? CurrentUser { get; set; }
    }
}