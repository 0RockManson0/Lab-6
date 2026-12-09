using System;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    /// <summary>
    /// Точка входа, меню и сценарии проверки заданий.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Запускает приложение.
        /// </summary>
        private static void Main()
        {
            ConfigureConsole();
            PrintHeader();
            RunMenu();
            Console.WriteLine("Выход.");
        }

        /// <summary>
        /// Настраивает кодировку консоли.
        /// </summary>
        private static void ConfigureConsole()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
        }

        /// <summary>
        /// Печатает заголовок работы.
        /// </summary>
        private static void PrintHeader()
        {
            Console.WriteLine("Лабораторная работа №6");
            Console.WriteLine(
                "Делегаты, интерфейсы и шаблоны ООП");
        }

        /// <summary>
        /// Печатает список заданий.
        /// </summary>
        private static void PrintMenu()
        {
            Console.WriteLine(
                "\n======================================");
            Console.WriteLine("1 — Калькулятор (делегаты)");
            Console.WriteLine("2 — Расширяющие методы");
            Console.WriteLine("3 — Анонимные типы");
            Console.WriteLine(
                "4 — Кот (интерфейс и прокси)");
            Console.WriteLine(
                "5 — Дроби (перегрузки и декоратор)");
            Console.WriteLine("0 — Выход");
        }

        /// <summary>
        /// Печатает заголовок задания.
        /// </summary>
        /// <param name="number">Номер задания.</param>
        /// <param name="title">Название задания.</param>
        private static void PrintTaskHeader(
            int number, string title)
        {
            Console.WriteLine();
            Console.WriteLine(
                "Задание " + number + ". " + title);
        }

        /// <summary>
        /// Выполняет главный цикл меню.
        /// </summary>
        private static void RunMenu()
        {
            bool running = true;
            while (running)
            {
                int choice = 0;
                try
                {
                    PrintMenu();
                    choice = ConsoleHelper.ReadIntInRange(
                        "Ваш выбор: ", 0, 5);
                    running = Dispatch(choice);
                }
                catch (Exception exception)
                {
                    Console.WriteLine(
                        "\nОШИБКА: " + exception.Message);
                    choice = -1;
                }

                if (running && choice != 0)
                {
                    ConsoleHelper.Pause();
                }
            }
        }

        /// <summary>
        /// Вызывает выбранное задание.
        /// </summary>
        /// <param name="choice">Номер пункта меню.</param>
        /// <returns>false, если выбран выход.</returns>
        private static bool Dispatch(int choice)
        {
            switch (choice)
            {
                case 0:
                    return false;
                case 1:
                    RunTask1();
                    return true;
                case 2:
                    RunTask2();
                    return true;
                case 3:
                    RunTask3();
                    return true;
                case 4:
                    RunTask4();
                    return true;
                case 5:
                    RunTask5();
                    return true;
                default:
                    return true;
            }
        }

        /// <summary>
        /// Читает операнд калькулятора.
        /// </summary>
        /// <param name="message">Текст подсказки.</param>
        /// <returns>Число в безопасном диапазоне.</returns>
        private static int ReadOperand(string message)
        {
            return ConsoleHelper.ReadIntInRange(
                message, -10000, 10000);
        }

        /// <summary>
        /// Читает дробь с проверкой знаменателя.
        /// Знаменатель ограничен диапазоном ±100, чтобы цепочка
        /// операций гарантированно не переполнила тип int.
        /// </summary>
        /// <param name="title">Название дроби.</param>
        /// <returns>Созданная дробь.</returns>
        private static Fraction ReadFraction(string title)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            int numerator = ConsoleHelper.ReadIntInRange(
                "Числитель (-1000..1000): ", -1000, 1000);
            int denominator = ConsoleHelper.ReadNonZeroInt(
                "Знаменатель (-100..100, не 0; " +
                "можно отрицательный): ", -100, 100);
            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Задание 1: делегаты и делегат как параметр.
        /// </summary>
        private static void RunTask1()
        {
            PrintTaskHeader(1, "Калькулятор");
            int a = ReadOperand("Первое число: ");
            int b = ReadOperand("Второе число: ");
            TestDelegateCalls(a, b);
            TestDelegateAsParameter(a, b);
        }

        /// <summary>
        /// Создаёт экземпляры делегата и вызывает их.
        /// </summary>
        /// <param name="a">Первый операнд.</param>
        /// <param name="b">Второй операнд.</param>
        private static void TestDelegateCalls(int a, int b)
        {
            Console.WriteLine(
                "\n1) Экземпляры делегата и их вызов:");
            MathOperation add = Calculator.Add;
            MathOperation subtract = Calculator.Subtract;
            MathOperation multiply = Calculator.Multiply;
            Console.WriteLine(
                a + " + " + b + " = " + add(a, b));
            Console.WriteLine(
                a + " - " + b + " = " + subtract(a, b));
            Console.WriteLine(
                a + " * " + b + " = " + multiply(a, b));
        }

        /// <summary>
        /// Передаёт методы в Calculate как делегаты.
        /// </summary>
        /// <param name="a">Первый операнд.</param>
        /// <param name="b">Второй операнд.</param>
        private static void TestDelegateAsParameter(
            int a, int b)
        {
            Console.WriteLine(
                "\n2) Делегат как параметр Calculate:");
            Console.WriteLine(
                "Calculate(+): " +
                Calculator.Calculate(a, b, Calculator.Add));
            Console.WriteLine(
                "Calculate(-): " +
                Calculator.Calculate(a, b, Calculator.Subtract));
            Console.WriteLine(
                "Calculate(*): " +
                Calculator.Calculate(a, b, Calculator.Multiply));
        }

        /// <summary>
        /// Задание 2: расширяющие методы.
        /// </summary>
        private static void RunTask2()
        {
            PrintTaskHeader(2, "Расширяющие методы");
            TestPalindrome();
            TestSumEven();
        }

        /// <summary>
        /// Проверяет строку на палиндром.
        /// </summary>
        private static void TestPalindrome()
        {
            string text = ConsoleHelper.ReadString(
                "\nСтрока для проверки на палиндром: ", 60);
            Console.WriteLine(
                "«" + text + "» — палиндром: " +
                text.IsPalindrome());
        }

        /// <summary>
        /// Считает сумму чётных элементов списка.
        /// </summary>
        private static void TestSumEven()
        {
            int count = ConsoleHelper.ReadIntInRange(
                "\nКоличество чисел (1-20): ", 1, 20);
            List<int> numbers = new List<int>();
            int i = 0;
            for (i = 0; i < count; i++)
            {
                numbers.Add(ConsoleHelper.ReadIntInRange(
                    "Число " + (i + 1) +
                    " (-1000..1000): ", -1000, 1000));
            }

            Console.Write("Список: ");
            for (i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i] + " ");
            }

            Console.WriteLine();
            Console.WriteLine(
                "Сумма чётных (SumEven): " + numbers.SumEven());
        }

        /// <summary>
        /// Задание 3: анонимные типы.
        /// </summary>
        private static void RunTask3()
        {
            PrintTaskHeader(3, "Анонимные типы");
            TestAnonymousFromBook();
            TestAnonymousArray();
        }

        /// <summary>
        /// Создаёт анонимный объект из книги.
        /// </summary>
        private static void TestAnonymousFromBook()
        {
            string title = ConsoleHelper.ReadString(
                "\nНазвание книги: ", 60);
            string author = ConsoleHelper.ReadString(
                "Автор книги: ", 60);
            int year = ConsoleHelper.ReadIntInRange(
                "Год издания (1000-2100): ", 1000, 2100);
            Book book = new Book(title, author, year);
            Console.WriteLine("Книга: " + book);

            var shortInfo = new { book.Title, book.Author };
            Console.WriteLine(
                "Анонимный объект: Title = " + shortInfo.Title +
                ", Author = " + shortInfo.Author);
        }

        /// <summary>
        /// Печатает массив анонимных координат.
        /// </summary>
        private static void TestAnonymousArray()
        {
            Random random = new Random();
            var points = new[]
            {
                new { X = random.Next(-100, 101),
                      Y = random.Next(-100, 101) },
                new { X = random.Next(-100, 101),
                      Y = random.Next(-100, 101) },
                new { X = random.Next(-100, 101),
                      Y = random.Next(-100, 101) },
                new { X = random.Next(-100, 101),
                      Y = random.Next(-100, 101) },
                new { X = random.Next(-100, 101),
                      Y = random.Next(-100, 101) }
            };

            Console.WriteLine("\nМассив анонимных координат:");
            int i = 0;
            for (i = 0; i < points.Length; i++)
            {
                Console.WriteLine(
                    (i + 1) + ") X = " + points[i].X +
                    ", Y = " + points[i].Y);
            }
        }

        /// <summary>
        /// Задание 4: кот, интерфейс и подсчёт мяуканий.
        /// </summary>
        private static void RunTask4()
        {
            PrintTaskHeader(4, "Кот");
            TestCatMeow();
            TestMeowInterface();
            TestMeowCount();
        }

        /// <summary>
        /// Проверяет мяуканье без параметров и с числом повторов.
        /// </summary>
        private static void TestCatMeow()
        {
            string name = ConsoleHelper.ReadStringOrDefault(
                "\nИмя кота (Enter — Барсик): ", "Барсик", 30);
            Cat cat = new Cat(name);
            Console.WriteLine("Создан: " + cat);
            cat.Meow();
            cat.Meow(3);
        }

        /// <summary>
        /// Передаёт набор мяукающих объектов в общий метод.
        /// </summary>
        private static void TestMeowInterface()
        {
            string catName = ConsoleHelper.ReadStringOrDefault(
                "\nИмя второго кота (Enter — Мурка): ",
                "Мурка", 30);
            string parrotName = ConsoleHelper.ReadStringOrDefault(
                "Кличка попугая (Enter — Кеша): ",
                "Кеша", 30);
            int times = ConsoleHelper.ReadIntInRange(
                "Сколько раз мяукать каждому (1-5): ", 1, 5);
            IMeowable[] group =
            {
                new Cat(catName),
                new Parrot(parrotName)
            };

            Console.WriteLine("\nМетод для всех мяукающих:");
            MakeAllMeow(group, times);
        }

        /// <summary>
        /// Считает мяуканья через прокси, не изменяя кота.
        /// </summary>
        private static void TestMeowCount()
        {
            string name = ConsoleHelper.ReadStringOrDefault(
                "\nИмя кота для подсчёта (Enter — Барсик): ",
                "Барсик", 30);
            int times = ConsoleHelper.ReadIntInRange(
                "Сколько раз мяукать (1-5): ", 1, 5);
            Cat cat = new Cat(name);
            MeowCounterProxy proxy = new MeowCounterProxy(cat);
            MakeAllMeow(new IMeowable[] { proxy }, times);
            Console.WriteLine(
                "Кот мяукал раз: " + proxy.Count);
            Console.WriteLine("Прокси: " + proxy);
        }

        /// <summary>
        /// Вызывает мяуканье у каждого объекта заданное число раз.
        /// </summary>
        /// <param name="animals">Набор мяукающих объектов.</param>
        /// <param name="times">Число вызовов для каждого.</param>
        /// <exception cref="ArgumentNullException">
        /// Набор не задан.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Число вызовов не положительное.
        /// </exception>
        private static void MakeAllMeow(
            IMeowable[] animals, int times)
        {
            if (animals == null)
            {
                throw new ArgumentNullException(nameof(animals));
            }

            if (times <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(times),
                    "Число вызовов должно быть больше нуля.");
            }

            int i = 0;
            int j = 0;
            for (i = 0; i < animals.Length; i++)
            {
                if (animals[i] == null)
                {
                    continue;
                }

                for (j = 0; j < times; j++)
                {
                    animals[i].Meow();
                }
            }
        }

        /// <summary>
        /// Задание 5: дроби, сравнение, клонирование, кэш.
        /// </summary>
        private static void RunTask5()
        {
            PrintTaskHeader(5, "Дроби");
            Fraction first = ReadFraction("Дробь f1:");
            Fraction second = ReadFraction("Дробь f2:");
            Fraction third = ReadFraction("Дробь f3:");
            int number = ConsoleHelper.ReadNonZeroInt(
                "\nЦелое число k (-1000..1000, не 0): ",
                -1000, 1000);
            TestFractionOperations(first, second, number);
            TestFractionExpression(first, second, third);
            TestFractionEquality(first, second);
            TestFractionClone(first);
            TestCachedFraction(first);
        }

        /// <summary>
        /// Печатает примеры всех арифметических операций.
        /// </summary>
        /// <param name="first">Первая дробь.</param>
        /// <param name="second">Вторая дробь.</param>
        /// <param name="number">Целое число.</param>
        private static void TestFractionOperations(
            Fraction first, Fraction second, int number)
        {
            Console.WriteLine("\nОперации дробь — дробь:");
            Console.WriteLine(
                first + " + " + second + " = " + (first + second));
            Console.WriteLine(
                first + " - " + second + " = " + (first - second));
            Console.WriteLine(
                first + " * " + second + " = " + (first * second));
            if (second.Numerator != 0)
            {
                Console.WriteLine(
                    first + " / (" + second + ") = " +
                    (first / second));
            }
            else
            {
                Console.WriteLine(
                    "Деление на f2 пропущено: числитель 0.");
            }

            Console.WriteLine("\nОперации дробь — число:");
            Console.WriteLine(
                first + " + " + number + " = " + (first + number));
            Console.WriteLine(
                first + " - " + number + " = " + (first - number));
            Console.WriteLine(
                first + " * " + number + " = " + (first * number));
            Console.WriteLine(
                first + " / " + number + " = " + (first / number));
            Console.WriteLine(
                number + " + " + first + " = " + (number + first));
            Console.WriteLine(
                number + " - " + first + " = " + (number - first));
            Console.WriteLine(
                number + " * " + first + " = " + (number * first));
            if (first.Numerator != 0)
            {
                Console.WriteLine(
                    number + " / (" + first + ") = " +
                    (number / first));
            }
            else
            {
                Console.WriteLine(
                    "Деление числа на f1 пропущено: числитель 0.");
            }
        }

        /// <summary>
        /// Вычисляет выражение (f1 + f2) / f3 - 5.
        /// Промежуточные результаты сокращаются, чтобы
        /// не переполнить разрядную сетку int.
        /// </summary>
        /// <param name="first">Первая дробь.</param>
        /// <param name="second">Вторая дробь.</param>
        /// <param name="third">Третья дробь.</param>
        private static void TestFractionExpression(
            Fraction first, Fraction second, Fraction third)
        {
            Console.WriteLine("\nВыражение (f1 + f2) / f3 - 5:");
            if (third.Numerator == 0)
            {
                Console.WriteLine(
                    "Пропущено: числитель f3 равен 0.");
                return;
            }

            Fraction sum = (first + second).Reduce();
            Fraction quotient = (sum / third).Reduce();
            Fraction result = quotient - 5;
            Console.WriteLine(
                "(" + first + " + " + second + ") / (" +
                third + ") - 5 = " + result);
            Console.WriteLine(
                "После сокращения: " + result.Reduce());
        }

        /// <summary>
        /// Проверяет сравнение дробей по состоянию.
        /// </summary>
        /// <param name="first">Первая дробь.</param>
        /// <param name="second">Вторая дробь.</param>
        private static void TestFractionEquality(
            Fraction first, Fraction second)
        {
            Fraction same = new Fraction(
                first.Numerator, first.Denominator);
            Console.WriteLine("\nСравнение по состоянию:");
            Console.WriteLine(
                first + " Equals " + same + " → " +
                first.Equals(same));
            Console.WriteLine(
                first + " == " + second + " → " +
                (first == second));
            Console.WriteLine(
                first + " != " + second + " → " +
                (first != second));
            Console.WriteLine(
                "Хеш-коды совпадают: " +
                (first.GetHashCode() == same.GetHashCode()));
        }

        /// <summary>
        /// Проверяет независимость клонированной дроби.
        /// </summary>
        /// <param name="first">Исходная дробь.</param>
        private static void TestFractionClone(Fraction first)
        {
            Fraction clone = (Fraction)first.Clone();
            Console.WriteLine("\nКлонирование (ICloneable):");
            Console.WriteLine(
                "Оригинал: " + first + ", клон: " + clone);
            Console.WriteLine(
                "Один и тот же объект? " +
                ReferenceEquals(first, clone));
            clone.SetNumerator(clone.Numerator + 1);
            Console.WriteLine(
                "Клон изменён: " + clone +
                ", оригинал: " + first);
        }

        /// <summary>
        /// Проверяет работу обобщённого кэширующего декоратора.
        /// </summary>
        /// <param name="first">Исходная дробь.</param>
        private static void TestCachedFraction(Fraction first)
        {
            Console.WriteLine("\nКэширующий декоратор:");
            Fraction copy = (Fraction)first.Clone();
            CachedFraction<Fraction> cached =
                new CachedFraction<Fraction>(copy);
            Console.WriteLine(
                "1-й вызов: " + cached.GetRealValue());
            Console.WriteLine(
                "2-й вызов: " + cached.GetRealValue());
            Console.WriteLine(
                "3-й вызов: " + cached.GetRealValue());
            Console.WriteLine(
                "Реальных вычислений: " + cached.Calculations);

            int numerator = ConsoleHelper.ReadIntInRange(
                "Новый числитель (-1000..1000): ",
                -1000, 1000);
            cached.SetNumerator(numerator);
            Console.WriteLine(
                "После смены числителя: " + cached.GetRealValue());
            Console.WriteLine(
                "Реальных вычислений: " + cached.Calculations);
        }
    }
}