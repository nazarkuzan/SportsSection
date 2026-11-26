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

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== СПОРТИВНА СЕКЦІЯ (Облік вихованців) ===");
                Console.WriteLine("1 — довідка про програму та поля сутності");
                Console.WriteLine("2 — табулювання вартості абонементу");
                Console.WriteLine("3 — таблиця тренувальних годин за секціями та днями");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowCostTable();
                        Pause();
                        break;
                    case "3":
                        ShowTrainingTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;
                    default:
                        Console.WriteLine("Помилка: немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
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

        static void ShowCostTable()
        {
            Console.WriteLine("=== Таблиця вартості тренувань залежно від терміну ===");
            Console.WriteLine("Тариф: 850.00 грн/міс + реєстраційний внесок 150.00 грн (знижка 10% від 3.0 міс.)\n");

            double from = 0.5;
            double to = 5.0;
            double step = 0.5;
            double monthlyRate = 850.0;
            double regFee = 150.0;

            Console.WriteLine($"{"Термін (міс.)",14} | {"Вартість (грн)",16}");
            Console.WriteLine(new string('-', 33));

            for (double months = from; months <= to + 1e-9; months += step)
            {
                double totalCost = months * monthlyRate + regFee;
                if (months >= 3.0)
                {
                    totalCost *= 0.90;
                }

                Console.WriteLine($"{months,14:F1} | {totalCost,16:F2}");
            }
        }

        static void ShowTrainingTable()
        {
            Console.WriteLine("=== Звіт: Навантаження (год) за видами спорту (рядки) та днями (стовпці) ===");

            Console.Write("Введіть кількість видів спорту (рядків): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків має бути цілим додатним числом.");
                return;
            }

            Console.Write("Введіть кількість тренувальних днів (стовпців): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути цілим додатним числом.");
                return;
            }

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
    }
}