using System;

namespace Lab6
{
    /// <summary>
    /// Бинарная операция над двумя целыми числами.
    /// </summary>
    /// <param name="a">Первый операнд.</param>
    /// <param name="b">Второй операнд.</param>
    /// <returns>Целочисленный результат операции.</returns>
    public delegate int MathOperation(int a, int b);

    /// <summary>
    /// Арифметические операции и вызов переданного делегата.
    /// </summary>
    public static class Calculator
    {
        /// <summary>
        /// Складывает два числа.
        /// </summary>
        /// <param name="a">Первое слагаемое.</param>
        /// <param name="b">Второе слагаемое.</param>
        /// <returns>Сумма чисел.</returns>
        public static int Add(int a, int b)
        {
            return a + b;
        }

        /// <summary>
        /// Вычитает второе число из первого.
        /// </summary>
        /// <param name="a">Уменьшаемое.</param>
        /// <param name="b">Вычитаемое.</param>
        /// <returns>Разность чисел.</returns>
        public static int Subtract(int a, int b)
        {
            return a - b;
        }

        /// <summary>
        /// Умножает два числа.
        /// </summary>
        /// <param name="a">Первый множитель.</param>
        /// <param name="b">Второй множитель.</param>
        /// <returns>Произведение чисел.</returns>
        public static int Multiply(int a, int b)
        {
            return a * b;
        }

        /// <summary>
        /// Применяет переданную операцию к двум числам.
        /// </summary>
        /// <param name="a">Первый операнд.</param>
        /// <param name="b">Второй операнд.</param>
        /// <param name="operation">Делегат с операцией.</param>
        /// <returns>Результат операции.</returns>
        /// <exception cref="ArgumentNullException">
        /// Делегат не задан.
        /// </exception>
        public static int Calculate(
            int a, int b, MathOperation operation)
        {
            if (operation == null)
            {
                throw new ArgumentNullException(
                    nameof(operation));
            }

            return operation(a, b);
        }
    }
}