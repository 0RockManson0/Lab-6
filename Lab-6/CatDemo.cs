using System;

namespace Lab6
{
    /// <summary>
    /// Демонстрация задания 4: кот, интерфейс, прокси.
    /// </summary>
    internal static class CatDemo
    {
        /// <summary>
        /// Выполняет три подзадания про мяуканье.
        /// </summary>
        public static void Run()
        {
            Console.WriteLine(
                "\n=== Задание 4. Кот ===");
            string name = ConsoleHelper.ReadStringOrDefault(
                "Имя кота (Enter — Барсик): ", "Барсик");
            Cat cat = new Cat(name);
            Console.WriteLine("Создан: " + cat);

            int once = 1;
            int three = 3;
            cat.Meow();
            cat.Meow(three);
            Console.WriteLine(
                "(вызовы: Meow() и Meow(" + three + "))");

            int times = ConsoleHelper.ReadIntInRange(
                "\nСколько раз мяукать каждому (1-5): ",
                1, 5);
            string secondName = ConsoleHelper.ReadString(
                "Имя второго кота: ", 30);
            string parrotName = ConsoleHelper.ReadString(
                "Кличка попугая: ", 30);

            Cat second = new Cat(secondName);
            Parrot parrot = new Parrot(parrotName);
            IMeowable[] group = { second, parrot };

            Console.WriteLine("\nМетод для всех мяукающих:");
            MeowHelper.MakeAllMeow(group, times);

            Console.WriteLine(
                "\nПодсчёт через прокси (кот не изменён):");
            Cat counted = new Cat(name);
            MeowCounterProxy proxy =
                new MeowCounterProxy(counted);
            MeowHelper.MakeAllMeow(
                new IMeowable[] { proxy }, times);
            Console.WriteLine(
                "Кот мяукал раз: " + proxy.Count);
            Console.WriteLine("Прокси: " + proxy);
        }
    }
}