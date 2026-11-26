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
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;
                    case "3":
                        Console.WriteLine("Поки не зроблено.");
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
    }
}