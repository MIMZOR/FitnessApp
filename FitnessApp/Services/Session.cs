using FitnessApp.Models;
using FitnessApp.Services.Interfaces;

namespace FitnessApp.Services
{
    public class Session : ISession
    {
        public User? CurrentUser { get; set; }
    }
}
