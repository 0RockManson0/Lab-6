using System;

namespace Lab6
{
    /// <summary>
    /// Попугай, который тоже умеет мяукать.
    /// Второй произвольный класс для проверки интерфейса.
    /// </summary>
    public class Parrot : IMeowable
    {
        /// <summary>
        /// Кличка попугая.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Создаёт попугая с указанной кличкой.
        /// </summary>
        /// <param name="name">Кличка попугая.</param>
        /// <exception cref="ArgumentException">
        /// Кличка пустая или состоит из пробелов.
        /// </exception>
        public Parrot(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Кличка не может быть пустой.",
                    nameof(name));
            }

            Name = name;
        }

        /// <summary>
        /// Попугай подражает мяуканью.
        /// </summary>
        public void Meow()
        {
            Console.WriteLine(Name + " (попугай): мяу!");
        }

        /// <summary>
        /// Возвращает текстовую форму вида «попугай: Кличка».
        /// </summary>
        /// <returns>Строковое представление попугая.</returns>
        public override string ToString()
        {
            return "попугай: " + Name;
        }
    }
}