namespace Lab6
{
    /// <summary>
    /// Расширяющие методы для строк.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Проверяет, читается ли строка одинаково
        /// слева направо и справа налево.
        /// Встроенные методы не используются:
        /// сравнение идёт посимвольно с двух концов.
        /// </summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <returns>true, если строка является палиндромом.</returns>
        public static bool IsPalindrome(this string value)
        {
            if (value == null)
            {
                return false;
            }

            int left = 0;
            int right = value.Length - 1;
            while (left < right)
            {
                if (value[left] != value[right])
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }
    }
}