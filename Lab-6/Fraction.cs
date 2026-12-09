using System;

namespace Lab6
{
    /// <summary>
    /// Дробь с целыми числителем и знаменателем.
    /// Знак хранится в числителе, знаменатель всегда положителен.
    /// Все операции возвращают новую дробь, операнды не изменяются.
    /// </summary>
    public class Fraction : IFraction, ICloneable
    {
        private int _numerator;
        private int _denominator;

        /// <summary>
        /// Числитель дроби.
        /// </summary>
        public int Numerator
        {
            get { return _numerator; }
            set { SetNumerator(value); }
        }

        /// <summary>
        /// Знаменатель дроби, всегда больше нуля.
        /// </summary>
        public int Denominator
        {
            get { return _denominator; }
            set { SetDenominator(value); }
        }

        /// <summary>
        /// Создаёт дробь 0/1.
        /// </summary>
        public Fraction() : this(0, 1)
        {
        }

        /// <summary>
        /// Создаёт дробь с указанными числителем и знаменателем.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель, не ноль.</param>
        /// <exception cref="ArgumentException">
        /// Знаменатель равен нулю.
        /// </exception>
        /// <exception cref="OverflowException">
        /// Числитель после переноса знака выходит за диапазон int.
        /// </exception>
        public Fraction(int numerator, int denominator)
        {
            _numerator = numerator;
            _denominator = 1;
            SetDenominator(denominator);
        }

        /// <summary>
        /// Устанавливает числитель дроби.
        /// </summary>
        /// <param name="value">Новый числитель.</param>
        public void SetNumerator(int value)
        {
            _numerator = value;
        }

        /// <summary>
        /// Устанавливает знаменатель и переносит знак в числитель.
        /// </summary>
        /// <param name="value">Новый знаменатель, не ноль.</param>
        /// <exception cref="ArgumentException">
        /// Знаменатель равен нулю.
        /// </exception>
        /// <exception cref="OverflowException">
        /// Числитель после переноса знака выходит за диапазон int.
        /// </exception>
        public void SetDenominator(int value)
        {
            if (value == 0)
            {
                throw new ArgumentException(
                    "Знаменатель не может быть нулём.",
                    nameof(value));
            }

            long numerator = _numerator;
            long denominator = value;
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            if (numerator < int.MinValue ||
                numerator > int.MaxValue)
            {
                throw new OverflowException(
                    "Числитель выходит за диапазон int.");
            }

            _numerator = (int)numerator;
            _denominator = (int)denominator;
        }

        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        /// <returns>Числитель, делённый на знаменатель.</returns>
        public double GetRealValue()
        {
            return (double)_numerator / _denominator;
        }

        /// <summary>
        /// Возвращает строку вида «числитель/знаменатель».
        /// </summary>
        /// <returns>Строковое представление дроби.</returns>
        public override string ToString()
        {
            return _numerator + "/" + _denominator;
        }

        /// <summary>
        /// Сравнивает дроби по состоянию: равны при одинаковых
        /// числителе и знаменателе.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>true, если состояния совпадают.</returns>
        public override bool Equals(object obj)
        {
            Fraction other = obj as Fraction;
            if (other == null)
            {
                return false;
            }

            return _numerator == other._numerator &&
                _denominator == other._denominator;
        }

        /// <summary>
        /// Возвращает хеш-код, согласованный с Equals.
        /// </summary>
        /// <returns>Хеш-код состояния дроби.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(_numerator, _denominator);
        }

        /// <summary>
        /// Создаёт независимую копию дроби.
        /// </summary>
        /// <returns>Новый объект с теми же значениями.</returns>
        public object Clone()
        {
            return new Fraction(_numerator, _denominator);
        }

        /// <summary>
        /// Сокращает дробь и возвращает новый объект.
        /// Исходная дробь не изменяется.
        /// </summary>
        /// <returns>Сокращённая дробь.</returns>
        public Fraction Reduce()
        {
            long divisor = Gcd(_numerator, _denominator);
            if (divisor == 0)
            {
                divisor = 1;
            }

            return new Fraction(
                (int)(_numerator / divisor),
                (int)(_denominator / divisor));
        }

        /// <summary>
        /// Складывает две дроби.
        /// </summary>
        /// <param name="left">Первое слагаемое.</param>
        /// <param name="right">Второе слагаемое.</param>
        /// <returns>Новая дробь — сумма.</returns>
        public static Fraction operator +(
            Fraction left, Fraction right)
        {
            CheckOperands(left, right);
            long divisor = Gcd(
                left._denominator, right._denominator);
            long denominator =
                left._denominator / divisor * right._denominator;
            long numerator =
                left._numerator * (denominator / left._denominator) +
                right._numerator * (denominator / right._denominator);
            return Build(numerator, denominator);
        }

        /// <summary>
        /// Вычитает вторую дробь из первой.
        /// </summary>
        /// <param name="left">Уменьшаемое.</param>
        /// <param name="right">Вычитаемое.</param>
        /// <returns>Новая дробь — разность.</returns>
        public static Fraction operator -(
            Fraction left, Fraction right)
        {
            CheckOperands(left, right);
            long divisor = Gcd(
                left._denominator, right._denominator);
            long denominator =
                left._denominator / divisor * right._denominator;
            long numerator =
                left._numerator * (denominator / left._denominator) -
                right._numerator * (denominator / right._denominator);
            return Build(numerator, denominator);
        }

        /// <summary>
        /// Умножает две дроби.
        /// </summary>
        /// <param name="left">Первый множитель.</param>
        /// <param name="right">Второй множитель.</param>
        /// <returns>Новая дробь — произведение.</returns>
        public static Fraction operator *(
            Fraction left, Fraction right)
        {
            CheckOperands(left, right);
            long numerator =
                (long)left._numerator * right._numerator;
            long denominator =
                (long)left._denominator * right._denominator;
            return Build(numerator, denominator);
        }

        /// <summary>
        /// Делит первую дробь на вторую.
        /// </summary>
        /// <param name="left">Делимое.</param>
        /// <param name="right">Делитель.</param>
        /// <returns>Новая дробь — частное.</returns>
        /// <exception cref="DivideByZeroException">
        /// Числитель делителя равен нулю.
        /// </exception>
        public static Fraction operator /(
            Fraction left, Fraction right)
        {
            CheckOperands(left, right);
            if (right._numerator == 0)
            {
                throw new DivideByZeroException(
                    "Деление на дробь с нулевым числителем.");
            }

            long numerator =
                (long)left._numerator * right._denominator;
            long denominator =
                (long)left._denominator * right._numerator;
            return Build(numerator, denominator);
        }

        /// <summary>
        /// Складывает дробь и целое число.
        /// </summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая дробь — сумма.</returns>
        public static Fraction operator +(
            Fraction left, int right)
        {
            return left + new Fraction(right, 1);
        }

        /// <summary>
        /// Складывает целое число и дробь.
        /// </summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая дробь — сумма.</returns>
        public static Fraction operator +(
            int left, Fraction right)
        {
            return new Fraction(left, 1) + right;
        }

        /// <summary>
        /// Вычитает целое число из дроби.
        /// </summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая дробь — разность.</returns>
        public static Fraction operator -(
            Fraction left, int right)
        {
            return left - new Fraction(right, 1);
        }

        /// <summary>
        /// Вычитает дробь из целого числа.
        /// </summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая дробь — разность.</returns>
        public static Fraction operator -(
            int left, Fraction right)
        {
            return new Fraction(left, 1) - right;
        }

        /// <summary>
        /// Умножает дробь на целое число.
        /// </summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая дробь — произведение.</returns>
        public static Fraction operator *(
            Fraction left, int right)
        {
            return left * new Fraction(right, 1);
        }

        /// <summary>
        /// Умножает целое число на дробь.
        /// </summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая дробь — произведение.</returns>
        public static Fraction operator *(
            int left, Fraction right)
        {
            return new Fraction(left, 1) * right;
        }

        /// <summary>
        /// Делит дробь на целое число.
        /// </summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая дробь — частное.</returns>
        public static Fraction operator /(
            Fraction left, int right)
        {
            return left / new Fraction(right, 1);
        }

        /// <summary>
        /// Делит целое число на дробь.
        /// </summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая дробь — частное.</returns>
        public static Fraction operator /(
            int left, Fraction right)
        {
            return new Fraction(left, 1) / right;
        }

        /// <summary>
        /// Сравнивает две дроби по состоянию.
        /// </summary>
        /// <param name="left">Первая дробь.</param>
        /// <param name="right">Вторая дробь.</param>
        /// <returns>true, если состояния совпадают.</returns>
        public static bool operator ==(
            Fraction left, Fraction right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }

            return left.Equals(right);
        }

        /// <summary>
        /// Проверяет несовпадение состояний дробей.
        /// </summary>
        /// <param name="left">Первая дробь.</param>
        /// <param name="right">Вторая дробь.</param>
        /// <returns>true, если состояния различаются.</returns>
        public static bool operator !=(
            Fraction left, Fraction right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Вычисляет наибольший общий делитель.
        /// </summary>
        /// <param name="first">Первое число.</param>
        /// <param name="second">Второе число.</param>
        /// <returns>Неотрицательный общий делитель.</returns>
        private static long Gcd(long first, long second)
        {
            if (first < 0)
            {
                first = -first;
            }

            if (second < 0)
            {
                second = -second;
            }

            while (second != 0)
            {
                long rest = first % second;
                first = second;
                second = rest;
            }

            return first;
        }

        /// <summary>
        /// Проверяет операнды на отсутствие ссылки.
        /// </summary>
        /// <param name="left">Первый операнд.</param>
        /// <param name="right">Второй операнд.</param>
        /// <exception cref="ArgumentNullException">
        /// Один из операндов не задан.
        /// </exception>
        private static void CheckOperands(
            Fraction left, Fraction right)
        {
            if (left is null)
            {
                throw new ArgumentNullException(nameof(left));
            }

            if (right is null)
            {
                throw new ArgumentNullException(nameof(right));
            }
        }

        /// <summary>
        /// Собирает дробь из длинных значений с нормализацией
        /// знака и проверкой диапазона int.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель.</param>
        /// <returns>Новая дробь.</returns>
        /// <exception cref="OverflowException">
        /// Результат выходит за диапазон int.
        /// </exception>
        private static Fraction Build(
            long numerator, long denominator)
        {
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            if (numerator < int.MinValue ||
                numerator > int.MaxValue ||
                denominator > int.MaxValue)
            {
                throw new OverflowException(
                    "Результат выходит за диапазон int.");
            }

            return new Fraction(
                (int)numerator, (int)denominator);
        }
    }
}