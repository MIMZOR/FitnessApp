using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessApp.Services.States
{
    /// <summary>
    /// Состояние «тренировка идёт»: разрешает добавление подходов и завершение сессии.
    /// </summary>
    public class ActiveWorkoutState : IWorkoutState
    {
        public bool CanAddSet => true;

        public bool CanFinish => true;

        /// <summary>
        /// Возвращает текст статуса для активной тренировки.
        /// </summary>
        /// <returns>Сообщение о том, что тренировка активна и подходы можно записывать.</returns>
        public string GetStatusMessage() => "Тренировка активна. Записывайте подходы!";
    }
}
