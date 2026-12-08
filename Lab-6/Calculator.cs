using System;

namespace Lab6
{
    /// <summary>
    /// Арифметические операции и вызов делегата.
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
        /// <param name="op">Делегат с операцией.</param>
        /// <returns>Результат операции.</returns>
        public static int Calculate(
            int a, int b, MathOperation op)
        {
            if (op == null)
            {
                throw new ArgumentNullException(nameof(op));
            }

            return op(a, b);
        }
    }
}