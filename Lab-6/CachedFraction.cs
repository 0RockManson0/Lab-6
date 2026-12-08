using System;

namespace Lab6
{
    /// <summary>
    /// Структурный шаблон «Декоратор» в обобщённом виде:
    /// сам вычисляет и кэширует вещественное значение любой
    /// дроби, реализующей <see cref="IFraction"/>.
    /// При изменении числителя или знаменателя кэш сбрасывается.
    /// </summary>
    /// <typeparam name="T">Тип оборачиваемой дроби.</typeparam>
    public class CachedFraction<T> : IFraction
        where T : class, IFraction
    {
        private readonly T _inner;
        private double _cached;
        private bool _hasValue;
        private int _calculations;

        /// <summary>
        /// Число реальных вычислений значения.
        /// </summary>
        public int Calculations
        {
            get { return _calculations; }
        }

        /// <summary>
        /// Оборачивает дробь кэширующей обёрткой.
        /// </summary>
        /// <param name="inner">Оборачиваемая дробь.</param>
        /// <exception cref="ArgumentNullException">
        /// Дробь не задана.
        /// </exception>
        public CachedFraction(T inner)
        {
            if (inner == null)
            {
                throw new ArgumentNullException(nameof(inner));
            }

            _inner = inner;
            _hasValue = false;
            _calculations = 0;
        }

        /// <summary>
        /// Возвращает значение из кэша, а при его отсутствии
        /// вычисляет и запоминает его.
        /// </summary>
        /// <returns>Вещественное значение дроби.</returns>
        public double GetRealValue()
        {
            if (!_hasValue)
            {
                _cached = _inner.GetRealValue();
                _hasValue = true;
                _calculations++;
            }

            return _cached;
        }

        /// <summary>
        /// Устанавливает числитель и сбрасывает кэш.
        /// </summary>
        /// <param name="value">Новый числитель.</param>
        public void SetNumerator(int value)
        {
            _inner.SetNumerator(value);
            _hasValue = false;
        }

        /// <summary>
        /// Устанавливает знаменатель и сбрасывает кэш.
        /// </summary>
        /// <param name="value">Новый знаменатель.</param>
        public void SetDenominator(int value)
        {
            _inner.SetDenominator(value);
            _hasValue = false;
        }

        /// <summary>
        /// Возвращает представление обёрнутой дроби.
        /// </summary>
        /// <returns>Строка вида «числитель/знаменатель».</returns>
        public override string ToString()
        {
            return _inner.ToString();
        }
    }
}