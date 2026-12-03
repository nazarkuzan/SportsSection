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
            const int Capacity = 100;
            double[] values = new double[Capacity]; // тижневе навантаження вихованців (год)
            int count = 0;                          // скільки елементів зайнято

            bool running = true;

            while (running)
            {
                ShowMenu(count, Capacity);
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": RunCostTabulation(); Pause(); break;
                    case "3": ShowTrainingTable(); Pause(); break;
                    case "4":
                    {
                        double hours = ReadDouble("Введіть навантаження (год/тиждень, від 0 до 60): ", 0, 60);
                        int before = count;
                        AddValue(values, ref count, hours, Capacity);
                        if (count > before)
                        {
                            Console.WriteLine($"Значення додано. Номер: {count}.");
                        }
                        Pause();
                        break;
                    }
                    case "5":
                    {
                        int n = ReadInt("Скільки значень додати (від 1 до 100): ", 1, Capacity);
                        int added = 0;
                        for (int i = 0; i < n; i++)
                        {
                            if (count == Capacity)
                            {
                                Console.WriteLine("Місця більше немає.");
                                break;
                            }
                            double hours = ReadDouble($"Значення №{count + 1} (від 0 до 60): ", 0, 60);
                            AddValue(values, ref count, hours, Capacity);
                            added++;
                        }
                        Console.WriteLine($"Додано значень: {added}.");
                        Pause();
                        break;
                    }
                    case "6": PrintArray(values, count); Pause(); break;
                    case "7": PrintStatistics(values, count); Pause(); break;
                    case "8": ShowPassingDemo(); Pause(); break;
                    case "9":
                    {
                        // Номер збирається тут, у Main, і передається в метод параметром
                        int number = ReadInt("Номер елемента для видалення (від 1 до 100): ", 1, Capacity);
                        int before = count;
                        RemoveAt(values, ref count, number - 1);
                        if (count < before)
                        {
                            Console.WriteLine($"Елемент №{number} видалено.");
                        }
                        Pause();
                        break;
                    }
                    case "0": running = false; Console.WriteLine("Роботу завершено. До побачення!"); break;
                    default: Console.WriteLine("Помилка: немає такого пункту меню. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        static void ShowMenu(int count, int capacity)
        {
            Console.WriteLine("=== СПОРТИВНА СЕКЦІЯ (Облік вихованців) ===");
            Console.WriteLine($"Записів у масиві: {count} з {capacity}");
            Console.WriteLine("1 — довідка про програму та поля сутності");
            Console.WriteLine("2 — табулювання вартості абонементу");
            Console.WriteLine("3 — таблиця тренувальних годин за секціями та днями");
            Console.WriteLine("4 — додати одне значення");
            Console.WriteLine("5 — заповнити кілька значень");
            Console.WriteLine("6 — показати масив");
            Console.WriteLine("7 — показати статистику");
            Console.WriteLine("8 — дослід: значення і посилання");
            Console.WriteLine("9 — видалити за номером");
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

        // Додає значення в кінець масиву. Масив передається без ref (він посилальний),
        // лічильник — з ref, бо int передається копією.
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        // Видаляє елемент з індексом index (відлік з 0), зсуваючи решту вліво,
        // і зменшує лічильник. Неправильний індекс — повідомлення й вихід без змін.
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: елемента з таким номером немає. Нічого не змінено.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            values[count] = 0; // очищаємо звільнену комірку
        }

        // Виводить перші count елементів таблицею з номерами. Клавіатуру не читає.
        static void PrintArray(double[] values, int count)
        {
            Console.WriteLine("=== Вміст масиву (навантаження, год/тиждень) ===");

            if (count == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine($"{"№",4} | {"Годин",10}");
            Console.WriteLine(new string('-', 17));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} | {values[i],10:F1}");
            }

            Console.WriteLine($"Усього елементів: {count}");
        }

        // Повертає через out два результати: найбільше значення та його номер (з 1).
        // Для порожнього набору max = 0 і maxNumber = 0 (номер 0 означає «немає»).
        static void FindMax(double[] values, int count, out double max, out int maxNumber)
        {
            if (count == 0)
            {
                max = 0;
                maxNumber = 0;
                return;
            }

            max = values[0];
            maxNumber = 1;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                    maxNumber = i + 1;
                }
            }
        }

        // Повертає через out суму та середнє. Перевірка count > 0 захищає від ділення на нуль.
        static void Statistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        // Виводить статистику. Порожній набір обробляється окремо.
        static void PrintStatistics(double[] values, int count)
        {
            Console.WriteLine("=== Статистика навантаження ===");

            if (count == 0)
            {
                Console.WriteLine("Масив порожній — статистики немає.");
                return;
            }

            double sum;
            double average;
            Statistics(values, count, out sum, out average);

            double max;
            int maxNumber;
            FindMax(values, count, out max, out maxNumber);

            Console.WriteLine($"Кількість елементів: {count}");
            Console.WriteLine($"Сума годин:          {sum:F1}");
            Console.WriteLine($"Середнє значення:    {average:F2}");
            Console.WriteLine($"Найбільше значення:  {max:F1} (номер {maxNumber})");
        }

        // Метод намагається змінити int-параметр без ref: змінюється лише копія.
        static void TryChangeInt(int value)
        {
            value = value + 100;
            Console.WriteLine($"   Усередині методу: value = {value}");
        }

        // Метод змінює елемент масиву: масив посилальний, тож зміна видна ззовні.
        static void ChangeArrayElement(int[] prices)
        {
            prices[0] = prices[0] + 100;
            Console.WriteLine($"   Усередині методу: prices[0] = {prices[0]}");
        }

        // Метод підміняє масив цілком: нова адреса потрапляє лише в копію параметра.
        static void TryReplaceArray(int[] prices)
        {
            prices = new int[] { 1, 2, 3 };
            Console.WriteLine($"   Усередині методу: prices[0] = {prices[0]}");
        }

        // Дослід для звіту: значиме проти посилального
        static void ShowPassingDemo()
        {
            Console.WriteLine("=== Дослід: значиме і посилальне ===\n");

            int price = 50;
            Console.WriteLine("1) int без ref:");
            Console.WriteLine($"   До виклику:       price = {price}");
            TryChangeInt(price);
            Console.WriteLine($"   Після виклику:    price = {price}\n");

            int[] prices = { 50, 70, 90 };
            Console.WriteLine("2) Зміна елемента масиву:");
            Console.WriteLine($"   До виклику:       prices[0] = {prices[0]}");
            ChangeArrayElement(prices);
            Console.WriteLine($"   Після виклику:    prices[0] = {prices[0]}\n");

            Console.WriteLine("3) Підміна масиву цілком:");
            Console.WriteLine($"   До виклику:       prices[0] = {prices[0]}");
            TryReplaceArray(prices);
            Console.WriteLine($"   Після виклику:    prices[0] = {prices[0]}");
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
    }
}