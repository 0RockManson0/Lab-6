using System;
using System.Text;

namespace Lab6
{
    /// <summary>
    /// Точка входа и главное меню лабораторной работы.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Запускает меню выбора заданий.
        /// </summary>
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.WriteLine(
                "Лабораторная работа №6");
            Console.WriteLine(
                "Делегаты, интерфейсы и шаблоны ООП");

            bool running = true;
            while (running)
            {
                int choice = 0;
                try
                {
                    PrintMenu();
                    choice = ConsoleHelper.ReadIntInRange(
                        "Ваш выбор: ", 0, 5);
                    switch (choice)
                    {
                        case 0:
                            running = false;
                            break;
                        case 1:
                            CalculatorDemo.Run();
                            break;
                        case 2:
                            ExtensionsDemo.Run();
                            break;
                        case 3:
                            AnonymousTypesDemo.Run();
                            break;
                        case 4:
                            CatDemo.Run();
                            break;
                        case 5:
                            FractionDemo.Run();
                            break;
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine(
                        "\nОШИБКА: " + exception.Message);
                }

                if (running && choice != 0)
                {
                    ConsoleHelper.Pause();
                }
            }

            Console.WriteLine("Выход.");
        }

        /// <summary>
        /// Печатает список заданий.
        /// </summary>
        private static void PrintMenu()
        {
            Console.WriteLine(
                "\n======================================");
            Console.WriteLine("1 — Калькулятор (делегаты)");
            Console.WriteLine(
                "2 — Расширяющие методы");
            Console.WriteLine("3 — Анонимные типы");
            Console.WriteLine(
                "4 — Кот (интерфейс + прокси)");
            Console.WriteLine(
                "5 — Дроби (перегрузки + декоратор)");
            Console.WriteLine("0 — Выход");
        }
    }
}