using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jordan_Lab1_Variant8
{
    class ConsoleIO
    {
        private static int ReadInt(string prompt, int min, int max)//Метод зчитує з консолі ціле число, перевіряє
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine()?.Trim();
                if (int.TryParse(s, out int v) && v >= min && v <= max) return v;//Пробує перетворити рядок s у число.Якщо вдалося → повертає true.Якщо ні → false
                Console.WriteLine($"Введіть ціле число у діапазоні [{min}; {max}].");
            }
        }

        private static bool ReadYesNo(string prompt, bool defaultYes)
        {
            Console.Write(prompt);
            var s = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(s)) return defaultYes;
            return s == "y" || s == "yes" || s == "так" || s == "t";
        }

        private static double[,] ReadMatrix(int rows, int cols, string name)//Зчитує з консолі матрицю розміром rows × cols
        {
            Console.WriteLine($"Введіть матрицю {name} ({rows}×{cols}).");
            Console.WriteLine("Кожний рядок — числа через пробіл. Десятковий роздільник: крапка.");
            var a = new double[rows, cols];//Створюється двовимірний масив у пам’яті.

            for (int i = 0; i < rows; i++)//Проходимо по кожному рядку матриці.
            {
                while (true)
                {
                    Console.Write($"{name}[{i + 1}]: ");
                    var line = Console.ReadLine();
                    if (line == null) continue;//Якщо введення не вдалося — повторюємо спробу.

                    var parts = line.Split(new[] { ' ', '\t', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);//Розбиття рядка.Видаляє порожні елементи.
                    if (parts.Length != cols)//Перевірка кількості чисел
                    {
                        Console.WriteLine($"Потрібно {cols} чисел. Спробуйте ще раз.");
                        continue;
                    }

                    bool ok = true; //Перевірка кожного числа
                    for (int j = 0; j < cols; j++) //Проходимо по кожному числу у рядку.
                    {
                        if (!double.TryParse(parts[j], NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
                        {
                            ok = false; //Якщо число не розпізнане
                            break;
                        }
                        a[i, j] = v;//Записуємо значення в масив.
                    }

                    if (!ok)
                    {
                        Console.WriteLine("Не вдалося розпізнати числа. Використовуйте крапку для дробової частини.");
                        continue;
                    }
                    break;
                }
            }

            return a;
        }

        private static double[] ReadVector(int n, string name)//Метод зчитує з консолі вектор довжини n, перевіряє правильність введення та повертає double[].
        {
            Console.WriteLine($"\nВведіть вектор {name} (довжина {n}).");
            Console.WriteLine("Числа через пробіл. Десятковий роздільник: крапка.");

            while (true)
            {
                Console.Write($"{name}: ");
                var line = Console.ReadLine();
                if (line == null) continue;//Якщо введення з якоїсь причини не відбулося — повторюємо.

                var parts = line.Split(new[] { ' ', '\t', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);//Розбиття рядка
                if (parts.Length != n)//Перевірка кількості чисел
                {
                    Console.WriteLine($"Потрібно {n} чисел. Спробуйте ще раз.");
                    continue;
                }

                var b = new double[n];//Тут створюється вектор потрібної довжини.
                bool ok = true;//Прапорець успішності введення.
                for (int i = 0; i < n; i++)//Проходимо по кожному елементу.
                {
                    if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var v))//TryParse — безпечне перетворення.NumberStyles.Float — дозволяє дробові числа.CultureInfo.InvariantCulture — гарантує використання крапки як десяткового роздільника
                    {
                        ok = false;//Якщо число неправильне:Перериваємо перевірку.
                        break;
                    }
                    b[i] = v;
                }

                if (!ok) //Якщо було помилкове число.Повертаємось до початку циклу.
                {
                    Console.WriteLine("Не вдалося розпізнати числа. Використовуйте крапку для дробової частини.");
                    continue;
                }

                return b;
            }
        }

        // ---------------------- Printing ----------------------
        private static void PrintProtocol(List<string> protocol)
        {
            foreach (var block in protocol)//Проходимо по кожному елементу списку.
            {
                Console.WriteLine(block);
                Console.WriteLine(new string('-', 64));//Створюється рядок з 64 символів -.
            }
        }

        private static void PrintMatrix(double[,] m) //Виводить матрицю у форматованому вигляді.
        {
            Console.WriteLine(MatrixToString(m));
        }

        private static void PrintVector(double[] v)//Виводить вектор у зручному форматі.
        {
            for (int i = 0; i < v.Length; i++)//Проходимо по всіх елементах масиву.
                Console.WriteLine($"[{i + 1}] {v[i]:0.###}");//Нумерація з 1, а не з 0. .### — максимум 3 цифри після крапки
        }

        private static string MatrixToString(double[,] m)//Перетворює матрицю double[,] у красиво відформатований текст
        {
            int rows = m.GetLength(0);//кількість рядків
            int cols = m.GetLength(1);//кількість стовпців

            // determine width
            int width = 8;//Мінімальна ширина — 8 символів.
            for (int i = 0; i < rows; i++) //Проходимо по кожному елементу.
                for (int j = 0; j < cols; j++)
                {
                    string s = Format(m[i, j]);//Форматуємо число через Format(...)
                    width = Math.Max(width, s.Length + 2);//Визначаємо довжину рядка.Якщо число довше за поточну ширину — збільшуємо width.
                }

            var sb = new StringBuilder();//Побудова рядка
            for (int i = 0; i < rows; i++)//Формування кожного рядка
            {
                sb.Append("|"); //Початок рядка з лівої рамки.
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(Format(m[i, j]).PadLeft(width));
                }
                sb.Append(" |\n");//Закриваємо праву рамку і переходимо на новий рядок.
            }
            return sb.ToString();
        }

        private static string Format(double x)
        {
            // Усунення дуже малих чисел
            if (Math.Abs(x) < 1e-12) x = 0.0;

            //Перевірка "цілочисельності".
            if (Math.Abs(x - Math.Round(x)) < 1e-9) return ((long)Math.Round(x)).ToString(CultureInfo.InvariantCulture);

            //Виводимо як ціле число без .0
            return x.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static void Pause() //Затримує програму, поки користувач не натисне Enter.
        {
            Console.Write("\nНатисніть Enter, щоб повернутися в меню...");
            Console.ReadLine();
        }
    }
}

