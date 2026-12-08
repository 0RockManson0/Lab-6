using System;

namespace Lab6
{
    /// <summary>
    /// Кот с именем, умеющий мяукать.
    /// Счётчика мяуканий внутри нет: подсчёт делает прокси.
    /// </summary>
    public class Cat : IMeowable
    {
        /// <summary>Имя кота.</summary>
        public string Name { get; }

        /// <summary>
        /// Создаёт кота с обязательным именем.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        public Cat(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Имя кота не может быть пустым.",
                    nameof(name));
            }

            Name = name;
        }

        /// <summary>
        /// Мяукает один раз: «Имя: мяу!».
        /// </summary>
        public void Meow()
        {
            Console.WriteLine(Name + ": мяу!");
        }

        /// <summary>
        /// Мяукает N раз одной строкой:
        /// «Имя: мяу-мяу-...-мяу!».
        /// </summary>
        /// <param name="times">Число мяуканий, больше нуля.</param>
        public void Meow(int times)
        {
            if (times <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(times),
                    "Число мяуканий должно быть больше нуля.");
            }

            Console.Write(Name + ": ");
            int i = 0;
            for (i = 0; i < times; i++)
            {
                Console.Write("мяу");
                if (i < times - 1)
                {
                    Console.Write("-");
                }
            }

            Console.WriteLine("!");
        }

        /// <summary>
        /// Текстовая форма вида «кот: Имя».
        /// </summary>
        /// <returns>Строковое представление кота.</returns>
        public override string ToString()
        {
            return "кот: " + Name;
        }
    }
}