using System;

namespace Lab6
{
    /// <summary>
    /// Демонстрация задания 5: дроби, сравнение,
    /// клонирование и кэширующий декоратор.
    /// </summary>
    internal static class FractionDemo
    {
        /// <summary>
        /// Читает дробь с проверкой знаменателя.
        /// </summary>
        /// <param name="title">Название дроби.</param>
        /// <returns>Созданная дробь.</returns>
        private static Fraction ReadFraction(string title)
        {
            Console.WriteLine(title);
            int numerator = ConsoleHelper.ReadIntInRange(
                "Числитель (-10000..10000): ",
                -10000, 10000);
            int denominator = ConsoleHelper.ReadIntInRange(
                "Знаменатель (-10000..10000, не 0): ",
                -10000, 10000);
            while (denominator == 0)
            {
                Console.WriteLine(
                    "Знаменатель не может быть нулём.");
                denominator = ConsoleHelper.ReadIntInRange(
                    "Знаменатель: ", -10000, 10000);
            }

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Выполняет все подзадания про дроби.
        /// </summary>
        public static void Run()
        {
            Console.WriteLine(
                "\n=== Задание 5. Дроби ===");
            Fraction f1 = ReadFraction("Дробь f1:");
            Fraction f2 = ReadFraction("\nДробь f2:");
            Fraction f3 = ReadFraction("\nДробь f3:");
            int number = ConsoleHelper.ReadNonZeroInt(
                "\nЦелое число k (не 0): ");

            Console.WriteLine("\nОперации с дробями:");
            Console.WriteLine(
                f1 + " + " + f2 + " = " + (f1 + f2));
            Console.WriteLine(
                f1 + " - " + f2 + " = " + (f1 - f2));
            Console.WriteLine(
                f1 + " * " + f2 + " = " + (f1 * f2));
            if (f2.Numerator != 0)
            {
                Console.WriteLine(
                    f1 + " / " + f2 + " = " + (f1 / f2));
            }
            else
            {
                Console.WriteLine(
                    "Деление на f2 пропущено: числитель 0.");
            }

            Console.WriteLine("\nОперации с целым числом:");
            Console.WriteLine(
                f1 + " + " + number + " = " + (f1 + number));
            Console.WriteLine(
                f1 + " - " + number + " = " + (f1 - number));
            Console.WriteLine(
                f1 + " * " + number + " = " + (f1 * number));
            Console.WriteLine(
                f1 + " / " + number + " = " + (f1 / number));
            Console.WriteLine(
                number + " + " + f1 + " = " + (number + f1));
            Console.WriteLine(
                number + " - " + f1 + " = " + (number - f1));
            Console.WriteLine(
                number + " * " + f1 + " = " + (number * f1));
            if (f1.Numerator != 0)
            {
                Console.WriteLine(
                    number + " / " + f1 + " = " +
                    (number / f1));
            }

            Console.WriteLine("\nВыражение (f1 + f2) / f3 - 5:");
            if (f3.Numerator != 0)
            {
                Fraction result = (f1 + f2) / f3 - 5;
                Console.WriteLine(
                    "(" + f1 + " + " + f2 + ") / " + f3 +
                    " - 5 = " + result);
                Console.WriteLine(
                    "После сокращения: " + result.Reduce());
            }
            else
            {
                Console.WriteLine(
                    "Пропущено: числитель f3 равен 0.");
            }

            Console.WriteLine("\nСравнение по состоянию:");
            Fraction same = new Fraction(
                f1.Numerator, f1.Denominator);
            Console.WriteLine(
                f1 + " Equals " + same + " → " +
                f1.Equals(same));
            Console.WriteLine(
                f1 + " == " + f2 + " → " + (f1 == f2));
            Console.WriteLine(
                f1 + " != " + f2 + " → " + (f1 != f2));

            Console.WriteLine("\nКлонирование (ICloneable):");
            Fraction clone = (Fraction)f1.Clone();
            Console.WriteLine("Клон: " + clone);
            clone.SetNumerator(clone.Numerator + 1);
            Console.WriteLine(
                "Клон изменён: " + clone +
                ", оригинал: " + f1);

            Console.WriteLine(
                "\nИнтерфейс и кэширующий декоратор:");
            CachedFraction<Fraction> cached =
                new CachedFraction<Fraction>(f1);
            Console.WriteLine(
                "1-й вызов: " + cached.GetRealValue());
            Console.WriteLine(
                "2-й вызов: " + cached.GetRealValue());
            Console.WriteLine(
                "3-й вызов: " + cached.GetRealValue());
            Console.WriteLine(
                "Реальных вычислений: " +
                cached.Calculations);

            int newNumerator = ConsoleHelper.ReadIntInRange(
                "Новый числитель (-10000..10000): ",
                -10000, 10000);
            cached.SetNumerator(newNumerator);
            Console.WriteLine(
                "После смены числителя: " +
                cached.GetRealValue());
            Console.WriteLine(
                "Реальных вычислений: " +
                cached.Calculations);
        }
    }
}