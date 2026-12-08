using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Расширяющие методы для списка целых чисел.
    /// </summary>
    public static class IntListExtensions
    {
        /// <summary>
        /// Возвращает сумму только чётных элементов списка.
        /// </summary>
        /// <param name="numbers">Список чисел.</param>
        /// <returns>Сумма чётных элементов.</returns>
        public static int SumEven(this List<int> numbers)
        {
            if (numbers == null)
            {
                throw new ArgumentNullException(
                    nameof(numbers));
            }

            int sum = 0;
            int i = 0;
            for (i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] % 2 == 0)
                {
                    sum += numbers[i];
                }
            }

            return sum;
        }
    }
}