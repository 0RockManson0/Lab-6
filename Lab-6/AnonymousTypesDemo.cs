using System;

namespace Lab6
{
    /// <summary>
    /// Демонстрация задания 3: анонимные типы.
    /// </summary>
    internal static class AnonymousTypesDemo
    {
        /// <summary>
        /// Создаёт анонимный объект из книги
        /// и массив анонимных координат.
        /// </summary>
        public static void Run()
        {
            Console.WriteLine(
                "\n=== Задание 3. Анонимные типы ===");
            string title = ConsoleHelper.ReadString(
                "Название книги: ", 60);
            string author = ConsoleHelper.ReadString(
                "Автор книги: ", 60);
            int year = ConsoleHelper.ReadIntInRange(
                "Год издания (1000-2100): ", 1000, 2100);

            Book book = new Book(title, author, year);
            Console.WriteLine("Книга: " + book);

            var shortInfo = new { book.Title, book.Author };
            Console.WriteLine(
                "Анонимный объект: Title = " +
                shortInfo.Title + ", Author = " +
                shortInfo.Author);

            Random random = new Random();
            var points = new[]
            {
                new { X = random.Next(-100, 101),
                    Y = random.Next(-100, 101) },
                new { X = random.Next(-100, 101),
                    Y = random.Next(-100, 101) },
                new { X = random.Next(-100, 101),
                    Y = random.Next(-100, 101) },
                new { X = random.Next(-100, 101),
                    Y = random.Next(-100, 101) },
                new { X = random.Next(-100, 101),
                    Y = random.Next(-100, 101) }
            };

            Console.WriteLine("\nМассив координат:");
            int i = 0;
            foreach (var point in points)
            {
                i++;
                Console.WriteLine(
                    i + ") X = " + point.X +
                    ", Y = " + point.Y);
            }
        }
    }
}