using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessApp.Services.States
{
    public class ActiveWorkoutState : IWorkoutState
    {
        public bool CanAddSet => true;
        public bool CanFinish => true;
        public string GetStatusMessage() => "Тренировка активна. Записывайте подходы!";
    }
}
