using System;
using System.Text;

namespace SportsSection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Дані живуть у Main і передаються в методи параметрами
            double[] values = new double[100]; // тижневе навантаження вихованців (год)
            int count = 0;                     // скільки елементів зайнято

            bool running = true;

            while (running)
            {
                ShowMenu(count, values.Length);
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": RunCostTabulation(); Pause(); break;
                    case "3": ShowTrainingTable(); Pause(); break;
                    case "4":
                    {
                        // Введення збираємо тут, у Main, і передаємо в метод
                        double hours = ReadDouble("Введіть тижневе навантаження (год, від 0 до 40): ", 0, 40);
                        AddValue(values, ref count, hours, values.Length);
                        Console.WriteLine($"Лічильник у Main після виклику: {count}");
                        Pause();
                        break;
                    }
                    case "5": PrintArray(values, count); Pause(); break;
                    case "6": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "7": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "8": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "0": running = false; Console.WriteLine("Роботу завершено. До побачення!"); break;
                    default: Console.WriteLine("Помилка: немає такого пункту меню. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        static void ShowMenu(int count, int capacity)
        {
            Console.WriteLine("=== СПОРТИВНА СЕКЦІЯ (Облік вихованців) ===");
            Console.WriteLine($"Записів у сховищі: {count} з {capacity}");
            Console.WriteLine("1 — довідка про програму та поля сутності");
            Console.WriteLine("2 — табулювання вартості абонементу");
            Console.WriteLine("3 — таблиця тренувальних годин за секціями та днями");
            Console.WriteLine("4 — додати значення (навантаження, год)");
            Console.WriteLine("5 — показати масив");
            Console.WriteLine("6 — видалити за номером");
            Console.WriteLine("7 — показати статистику");
            Console.WriteLine("8 — дослід: значиме та посилальне");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про застосунок ===");
            Console.WriteLine("Тема проєкту: Спортивна секція (Варіант №12)");
            Console.WriteLine("Сутності: Користувач, Вихованець (головна), Вид спорту (довідник)");
            Console.WriteLine("Місткість сховища: 100 записів\n");

            Console.WriteLine("Перелік полів головної сутності «Вихованець» (7 полів):");
            Console.WriteLine("1. Id (int) — номер вихованця (призначається програмою)");
            Console.WriteLine("2. FullName (string) — прізвище та ім'я");
            Console.WriteLine("3. BirthYear (int) — рік народження");
            Console.WriteLine("4. SportId (int) — код виду спорту (з довідника)");
            Console.WriteLine("5. Rank (string) — спортивний розряд");
            Console.WriteLine("6. EnrollmentDate (DateTime) — дата вступу");
            Console.WriteLine("7. TrainingsPerWeek (int) — кількість тренувань на тиждень");
            Console.WriteLine("\nПідсумкова величина: розподіл вихованців за віковими групами.");
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введіть коректне дробове або ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double CalculateAbonementCost(double months, double monthlyRate, double regFee)
        {
            double totalCost = months * monthlyRate + regFee;
            if (months >= 3.0)
            {
                totalCost *= 0.90;
            }
            return totalCost;
        }

        static void RunCostTabulation()
        {
            Console.WriteLine("=== Налаштування параметрів табулювання ===");
            double from = ReadDouble("Введіть початковий термін (міс., від 0.5 до 12): ", 0.5, 12.0);
            double to = ReadDouble($"Введіть кінцевий термін (міс., від {from} до 24): ", from, 24.0);
            double step = ReadDouble("Введіть крок зміни терміну (міс., від 0.1 до 6): ", 0.1, 6.0);
            Console.WriteLine();

            PrintCostTable(from, to, step);
        }

        static void PrintCostTable(double from, double to, double step)
        {
            Console.WriteLine("=== Таблиця вартості тренувань залежно від терміну ===");
            Console.WriteLine("Тариф: 850.00 грн/міс + реєстраційний внесок 150.00 грн (знижка 10% від 3.0 міс.)\n");

            Console.WriteLine($"{"Термін (міс.)",14} | {"Вартість (грн)",16}");
            Console.WriteLine(new string('-', 33));

            for (double months = from; months <= to + 1e-9; months += step)
            {
                double cost = CalculateAbonementCost(months, 850.0, 150.0);
                Console.WriteLine($"{months,14:F1} | {cost,16:F2}");
            }
        }

        static void ShowTrainingTable()
        {
            Console.WriteLine("=== Звіт: Навантаження (год) за видами спорту (рядки) та днями (стовпці) ===");

            int rows = ReadInt("Введіть кількість видів спорту (рядків, від 1 до 20): ", 1, 20);
            int cols = ReadInt("Введіть кількість тренувальних днів (стовпців, від 1 до 14): ", 1, 14);
            Console.WriteLine();

            double[] colTotals = new double[cols];
            double grandTotal = 0;

            Console.Write($"{"Секція",10}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{"День " + col,10}");
            }
            Console.WriteLine($"{"Разом",12}");

            Console.WriteLine(new string('-', 10 + cols * 10 + 12));

            for (int row = 1; row <= rows; row++)
            {
                double rowSum = 0;
                Console.Write($"{"Вид #" + row,10}");

                for (int col = 1; col <= cols; col++)
                {
                    double hours = row * 1.5 + col * 0.5;
                    rowSum += hours;
                    colTotals[col - 1] += hours;
                    Console.Write($"{hours,10:F1}");
                }

                grandTotal += rowSum;
                Console.WriteLine($"{rowSum,12:F1}");
            }

            Console.WriteLine(new string('-', 10 + cols * 10 + 12));
            Console.Write($"{"Підсумок",10}");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colTotals[col],10:F1}");
            }
            Console.WriteLine($"{grandTotal,12:F1}");
        }

        // ===== Лаб 9 =====

        // Додає значення в масив. Масив передається без ref (посилальний тип),
        // лічильник — з ref (значимий тип, інакше зміна загубилась би).
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine($"Додано значення {newValue:F1}. Номер запису: {count}.");
        }

        // Виводить перші count елементів таблицею з номерами. Нічого не питає.
        static void PrintArray(double[] values, int count)
        {
            Console.WriteLine("=== Навантаження вихованців (год на тиждень) ===");

            if (count == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine($"{"№",4} | {"Годин",8}");
            Console.WriteLine(new string('-', 15));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} | {values[i],8:F1}");
            }

            Console.WriteLine(new string('-', 15));
            Console.WriteLine($"Записів: {count}");
        }
    }
}