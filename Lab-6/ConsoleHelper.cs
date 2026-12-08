using System;

namespace Lab6
{
    /// <summary>
    /// Проверенный ввод данных с клавиатуры.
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
        /// Читает целое число.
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
        /// Читает целое число, не равное нулю.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <returns>Ненулевое целое число.</returns>
        public static int ReadNonZeroInt(string message)
        {
            int value = ReadInt(message);
            while (value == 0)
            {
                Console.WriteLine(
                    "Значение не может быть нулём.");
                value = ReadInt(message);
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
        /// Читает строку или возвращает значение по умолчанию.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <param name="maxLength">Максимальная длина.</param>
        /// <returns>Введённая строка либо значение по умолчанию.</returns>
        public static string ReadStringOrDefault(
            string message, string defaultValue, int maxLength = 60)
        {
            string value = ReadLine(message);
            if (value.Length == 0)
            {
                return defaultValue;
            }

            while (value.Length > maxLength)
            {
                Console.WriteLine(
                    "Максимальная длина — " +
                    maxLength + " символов.");
                value = ReadLine(message);
            }

            return value;
        }

        /// <summary>
        /// Задаёт вопрос с ответом «да» или «нет».
        /// </summary>
        /// <param name="message">Текст вопроса.</param>
        /// <returns>true, если ответ положительный.</returns>
        public static bool ReadYesNo(string message)
        {
            string answer = ReadLine(message + " (д/н): ")
                .ToLowerInvariant();
            while (answer != "д" && answer != "да" &&
                answer != "y" && answer != "н" &&
                answer != "нет" && answer != "n")
            {
                Console.WriteLine("Введите 'д' или 'н'.");
                answer = ReadLine(message + " (д/н): ")
                    .ToLowerInvariant();
            }

            return answer == "д" || answer == "да" ||
                answer == "y";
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