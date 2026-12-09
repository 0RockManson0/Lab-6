using System;

namespace Lab6
{
    /// <summary>
    /// Проверяемый ввод данных с клавиатуры.
    /// </summary>
    internal static class ConsoleHelper
    {
        /// <summary>
        /// Печатает подсказку и читает строку.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <returns>Строка без пробелов по краям.</returns>
        private static string ReadLine(string message)
        {
            Console.Write(message);
            return (Console.ReadLine() ?? "").Trim();
        }

        /// <summary>
        /// Читает целое число, повторяя запрос при ошибке.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <returns>Введённое целое число.</returns>
        public static int ReadInt(string message)
        {
            int value = 0;
            while (!int.TryParse(ReadLine(message), out value))
            {
                Console.WriteLine(
                    "Ошибка. Введите целое число.");
            }

            return value;
        }

        /// <summary>
        /// Читает целое число в заданном диапазоне.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <param name="min">Нижняя граница включительно.</param>
        /// <param name="max">Верхняя граница включительно.</param>
        /// <returns>Число от min до max.</returns>
        public static int ReadIntInRange(
            string message, int min, int max)
        {
            int value = ReadInt(message);
            while (value < min || value > max)
            {
                Console.WriteLine(
                    "Число должно быть от " + min +
                    " до " + max + ".");
                value = ReadInt(message);
            }

            return value;
        }

        /// <summary>
        /// Читает строго положительное целое число.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <returns>Число больше нуля.</returns>
        public static int ReadPositiveInt(string message)
        {
            return ReadIntInRange(message, 1, int.MaxValue);
        }

        /// <summary>
        /// Читает целое число в диапазоне, не равное нулю.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <param name="min">Нижняя граница включительно.</param>
        /// <param name="max">Верхняя граница включительно.</param>
        /// <returns>Ненулевое число из диапазона.</returns>
        public static int ReadNonZeroInt(
            string message, int min, int max)
        {
            int value = ReadIntInRange(message, min, max);
            while (value == 0)
            {
                Console.WriteLine(
                    "Значение не может быть нулём.");
                value = ReadIntInRange(message, min, max);
            }

            return value;
        }

        /// <summary>
        /// Читает непустую строку ограниченной длины.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <param name="maxLength">Максимальная длина.</param>
        /// <returns>Непустая строка.</returns>
        public static string ReadString(
            string message, int maxLength = 60)
        {
            string value = ReadLine(message);
            while (value.Length == 0 || value.Length > maxLength)
            {
                Console.WriteLine(
                    "Нужна непустая строка не длиннее " +
                    maxLength + " символов.");
                value = ReadLine(message);
            }

            return value;
        }

        /// <summary>
        /// Читает строку либо возвращает значение по умолчанию.
        /// Пустой ввод на любой итерации означает выбор
        /// значения по умолчанию.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <param name="maxLength">Максимальная длина.</param>
        /// <returns>Введённая строка или значение по умолчанию.</returns>
        public static string ReadStringOrDefault(
            string message, string defaultValue,
            int maxLength = 60)
        {
            while (true)
            {
                string value = ReadLine(message);
                if (value.Length == 0)
                {
                    return defaultValue;
                }

                if (value.Length <= maxLength)
                {
                    return value;
                }

                Console.WriteLine(
                    "Максимальная длина — " +
                    maxLength + " символов.");
            }
        }

        /// <summary>
        /// Ожидает нажатия Enter.
        /// </summary>
        public static void Pause()
        {
            Console.Write("\nНажмите Enter для продолжения...");
            Console.ReadLine();
        }
    }
}