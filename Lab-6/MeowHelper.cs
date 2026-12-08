using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Работа с набором мяукающих объектов.
    /// </summary>
    public static class MeowHelper
    {
        /// <summary>
        /// Вызывает мяуканье у каждого объекта
        /// заданное число раз.
        /// </summary>
        /// <param name="animals">Мяукающие объекты.</param>
        /// <param name="times">Число вызовов для каждого.</param>
        public static void MakeAllMeow(
            IEnumerable<IMeowable> animals, int times)
        {
            if (animals == null)
            {
                throw new ArgumentNullException(
                    nameof(animals));
            }

            if (times <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(times),
                    "Число вызовов должно быть больше нуля.");
            }

            foreach (IMeowable animal in animals)
            {
                if (animal == null)
                {
                    continue;
                }

                int i = 0;
                for (i = 0; i < times; i++)
                {
                    animal.Meow();
                }
            }
        }
    }
}