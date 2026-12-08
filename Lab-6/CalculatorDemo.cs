using System;

namespace Lab6
{
    /// <summary>
    /// Демонстрация задания 1: делегаты.
    /// </summary>
    internal static class CalculatorDemo
    {
        /// <summary>
        /// Выполняет оба подзадания калькулятора.
        /// </summary>
        public static void Run()
        {
            Console.WriteLine(
                "\n=== Задание 1. Калькулятор ===");
            int a = ConsoleHelper.ReadIntInRange(
                "Первое число (-10000..10000): ",
                -10000, 10000);
            int b = ConsoleHelper.ReadIntInRange(
                "Второе число (-10000..10000): ",
                -10000, 10000);

            MathOperation add = Calculator.Add;
            MathOperation subtract = Calculator.Subtract;
            MathOperation multiply = Calculator.Multiply;

            Console.WriteLine("\n1) Вызов делегатов:");
            Console.WriteLine(
                a + " + " + b + " = " + add(a, b));
            Console.WriteLine(
                a + " - " + b + " = " + subtract(a, b));
            Console.WriteLine(
                a + " * " + b + " = " + multiply(a, b));

            Console.WriteLine(
                "\n2) Делегат как параметр Calculate:");
            Console.WriteLine(
                "Calculate = " +
                Calculator.Calculate(a, b, add));
            Console.WriteLine(
                "Calculate = " +
                Calculator.Calculate(a, b, subtract));
            Console.WriteLine(
                "Calculate = " +
                Calculator.Calculate(a, b, multiply));
        }
    }
}