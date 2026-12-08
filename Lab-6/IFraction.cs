namespace Lab6
{
    /// <summary>
    /// Интерфейс дроби: получение вещественного значения
    /// и установка числителя и знаменателя.
    /// </summary>
    public interface IFraction
    {
        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        /// <returns>Числитель, делённый на знаменатель.</returns>
        double GetRealValue();

        /// <summary>
        /// Устанавливает числитель дроби.
        /// </summary>
        /// <param name="value">Новый числитель.</param>
        void SetNumerator(int value);

        /// <summary>
        /// Устанавливает знаменатель дроби.
        /// </summary>
        /// <param name="value">Новый знаменатель, не ноль.</param>
        void SetDenominator(int value);
    }
}