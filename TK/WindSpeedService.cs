using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TK
{

    public static class WindSpeedService
    {
        /// <summary>
        /// Вычисляет скорость ветра по расстоянию и времени.
        /// </summary>
        /// Расстояние в метрах (натуральное число).
        /// Время в секундах (натуральное число, > 0).
        ///   true  — вернуть результат в км/ч;
        ///   false — вернуть результат в м/с.
        /// Скорость ветра в выбранных единицах.
        /// Если время равно нулю.
        public static double Calculate(uint distanceMeters, uint timeSeconds, bool useKmPerHour)
        {
            if (timeSeconds == 0)
                throw new ArgumentException("Время не может быть равно нулю.", nameof(timeSeconds));

            // Базовая скорость в м/с: v = s / t
            double speedMps = (double)distanceMeters / timeSeconds;

            // Перевод в км/ч при необходимости: 1 м/с = 3.6 км/ч
            return useKmPerHour ? speedMps * 3.6 : speedMps;
        }
    }
}

