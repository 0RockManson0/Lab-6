using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Расширяющие методы для строк и списков целых чисел.
    /// </summary>
    public static class TypeExtensions
    {
        /// <summary>
        /// Проверяет, читается ли строка одинаково слева направо
        /// и справа налево. Сравнение выполняется посимвольно
        /// с двух концов; встроенные методы определения
        /// палиндрома не используются. Регистр учитывается.
        /// </summary>
        /// <param name="text">Проверяемая строка.</param>
        /// <returns>true, если строка является палиндромом.</returns>
        public static bool IsPalindrome(this string text)
        {
            if (text == null)
            {
                return false;
            }

            int left = 0;
            int right = text.Length - 1;
            while (left < right)
            {
                if (text[left] != text[right])
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }

        /// <summary>
        /// Возвращает сумму только чётных элементов списка.
        /// </summary>
        /// <param name="numbers">Список целых чисел.</param>
        /// <returns>Сумма чётных элементов.</returns>
        /// <exception cref="ArgumentNullException">
        /// Список не задан.
        /// </exception>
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