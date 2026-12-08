using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Демонстрация задания 2: расширяющие методы.
    /// </summary>
    internal static class ExtensionsDemo
    {
        /// <summary>
        /// Проверяет палиндром и сумму чётных чисел.
        /// </summary>
        public static void Run()
        {
            Console.WriteLine(
                "\n=== Задание 2. Расширяющие методы ===");
            string text = ConsoleHelper.ReadString(
                "Строка для проверки на палиндром: ", 60);
            Console.WriteLine(
                "«" + text + "» — палиндром: " +
                text.IsPalindrome());

            int count = ConsoleHelper.ReadIntInRange(
                "\nКоличество чисел (1-20): ", 1, 20);
            List<int> numbers = new List<int>();
            int i = 0;
            for (i = 0; i < count; i++)
            {
                numbers.Add(ConsoleHelper.ReadIntInRange(
                    "Число " + (i + 1) +
                    " (-1000..1000): ", -1000, 1000));
            }

            Console.Write("Список: ");
            for (i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i] + " ");
            }

            Console.WriteLine();
            Console.WriteLine(
                "Сумма чётных (SumEven): " +
                numbers.SumEven());
        }
    }
}