using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessApp.Services.States
{
    /// <summary>
    /// Состояние «тренировка завершена»: запрещает добавление подходов и повторное завершение.
    /// </summary>
    public class CompletedWorkoutState : IWorkoutState
    {
        public bool CanAddSet => false;

        public bool CanFinish => false;

        public string GetStatusMessage() => "Тренировка завершена. Отличная работа!";
    }
}
