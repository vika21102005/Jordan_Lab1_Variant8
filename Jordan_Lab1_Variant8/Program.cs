using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Jordan_Lab1_Variant8
{
    internal static class Program
    {
        private const double Eps = 1e-9; //Константа «епсилон» для порівняння чисел з плаваючою комою.

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;//щоб програма завжди приймала крапку

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Практична робота №1 (part A)");
                Console.WriteLine();
                Console.WriteLine("Меню:");
                Console.WriteLine("  1) Завдання 1: Пошук оберненої матриці (A^-1)");
                Console.WriteLine("  2) Завдання 2: Обчислення рангу матриці");
                Console.WriteLine("  3) Завдання 3: Розв'язання СЛАР AX=B (через A^-1)");
                Console.WriteLine("  4) Демонстрація: Варіант 8 (AX=B) + протокол");
                Console.WriteLine("  5) Тестові приклади (2–3 приклади на кожне завдання)");
                Console.WriteLine("  0) Вихід");
                Console.Write("\nВаш вибір: ");

                var choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        TaskInverseManual();
                        break;
                    case "2":
                        TaskRankManual();
                        break;
                    case "3":
                        TaskSolveManual();
                        break;
                    case "4":
                        DemoVariant8();
                        break;
                    case "5":
                        RunTests();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Натисніть Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // ---------------------- TASK 1: Inverse ----------------------
        private static void TaskInverseManual()
        {
            Console.Clear();
            Console.WriteLine("Завдання 1. Пошук оберненої матриці C = A^-1 (ЗЖВ / Gauss–Jordan)\n");

            int n = ReadInt("Введіть розмірність n (квадратна матриця n×n): ", min: 1, max: 12);
            double[,] a = ReadMatrix(n, n, "A");

            bool verbose = ReadYesNo("Виводити протокол обчислень (кроки ЗЖВ)? [y/n] (y): ", defaultYes: true);

            try
            {
                var (inv, protocol) = InvertByGaussJordan(a, verbose);//виконує знаходження оберненої матриці методом Гаусса–Жордана. // Повертає два значення через кортеж://inv — обернена матриця A ^ -1//protocol — покроковий запис обчислень(якщо verbose = true)

                if (verbose) PrintProtocol(protocol);//Вивід протоколу

                Console.WriteLine("\nРезультат: C = A^-1");
                PrintMatrix(inv);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }

        // ---------------------- TASK 2: Rank ----------------------
        private static void TaskRankManual()
        {
            Console.Clear();
            Console.WriteLine("Завдання 2. Обчислення рангу матриці A (ЗЖВ / приведення до східчастого вигляду)\n");

            int m = ReadInt("Введіть кількість рядків m: ", min: 1, max: 20);
            int n = ReadInt("Введіть кількість стовпців n: ", min: 1, max: 20);
            double[,] a = ReadMatrix(m, n, "A");//. Введення матриці

            bool verbose = ReadYesNo("Виводити протокол обчислень (кроки приведення)? [y/n] (y): ", defaultYes: true);//Вибір виводу протоколу обчислень

            var (rank, protocol) = RankByElimination(a, verbose);//Обчислення рангу
            if (verbose) PrintProtocol(protocol);//Вивід протоколу 

            Console.WriteLine($"\nРезультат: rank(A) = {rank}");
            Pause();
        }

        // ---------------------- TASK 3: Solve AX=B via inverse ----------------------
        private static void TaskSolveManual()
        {
            Console.Clear();
            Console.WriteLine("Завдання 3. Розв'язання СЛАР AX=B через обернену матрицю (X = A^-1·B)\n");

            int n = ReadInt("Введіть розмірність n (квадратна матриця n×n): ", min: 1, max: 12);
            double[,] a = ReadMatrix(n, n, "A"); //Введення матриці A
            double[] b = ReadVector(n, "B");//Введення вектора B

            bool verbose = ReadYesNo("Виводити протокол обчислень (кроки ЗЖВ)? [y/n] (y): ", defaultYes: true);

            try
            {
                var (inv, protocol) = InvertByGaussJordan(a, verbose);//Викликається функція InvertByGaussJordan(a, verbose), яка знаходить A⁻¹.
                if (verbose) PrintProtocol(protocol);//Вивід протоколу

                Console.WriteLine("\nКрок: X = A^-1 · B");//Обчислення вектора X. і виконується множення оберненої матриці на вектор правих частин.
                var x = Multiply(inv, b);//функція множення матриці на вектор.

                Console.WriteLine("\nОбернена матриця C = A^-1:"); //Вивід оберненої матриці та розв’язку
                PrintMatrix(inv);
                Console.WriteLine("\nВектор розв'язку X:");
                PrintVector(x);

                // simple residual check
                var r = Multiply(a, x).Zip(b, (lhs, rhs) => lhs - rhs).ToArray();//Обчислюємо залишок (різницю) між AX та B, щоб перевірити правильність рішення.
                Console.WriteLine("\nПеревірка (A·X - B):");
                PrintVector(r);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }

        // ---------------------- Demo: Variant 8 ----------------------
        private static void DemoVariant8()
        {
            Console.Clear();
            Console.WriteLine("Демонстрація: Варіант 8 (розв'язати AX=B через A^-1)\n");

            double[,] A =
            {
                { -2,  5, -1 },
                { -1,  4, -2 },
                {  1,  3, -2 }
            };
            double[] B = { 4, 5, 6 };

            Console.WriteLine("Матриця A:");
            PrintMatrix(A);
            Console.WriteLine("\nВектор B:");
            PrintVector(B);

            Console.WriteLine("\nПротокол обчислень (кроки ЗЖВ для [A|I]):\n");

            var (inv, protocol) = InvertByGaussJordan(A, verbose: true);//Метод виконує зведення [A|I] до виду [I|A^-1]. inv — результат оберненої матриці A^-1.protocol — кроки обчислень.
            PrintProtocol(protocol);//виводить всі проміжні стани матриці

            Console.WriteLine("\nКрок: X = A^-1 · B");//Обчислення розв’язку X
            var x = Multiply(inv, B);//обчислює X = A^-1·B. Результат зберігається у векторі x.

            Console.WriteLine("\nОбернена матриця C = A^-1:");
            PrintMatrix(inv); //Виводимо A^-1, щоб користувач бачив результат обчислення.

            Console.WriteLine("\nРозв'язок X:");
            PrintVector(x);//Виводимо X, тобто розв’язок системи AX = B.

            Console.WriteLine("\nОчікувано для варіанта 8: X = (1, 1, -1)^T");
            Pause();
        }

        // ---------------------- Tests ----------------------
        private static void RunTests()
        {
            Console.Clear();
            Console.WriteLine("Тестові приклади (з методички)\n");

            // Task 1 (inverse) — 2 приклади
            var invTests = new List<double[,]>
            {
                new double[,] { { 5, -3, 7 }, { -1, 4, 3 }, { 6, -2, 5 } },
                new double[,] { { 6, 2, 5 }, { -3, 4, -1 }, { 1, 4, 3 } },
            };

            for (int t = 0; t < invTests.Count; t++)//Цикл проходить по всіх матрицях у списку.
            {
                Console.WriteLine($"[Завдання 1] Приклад {t + 1}: A");
                PrintMatrix(invTests[t]);//Виводить поточну матрицю A.
                try
                {
                    var (inv, _) = InvertByGaussJordan(invTests[t], verbose: false);//Викликається метод обернення. Повертається кортеж (обернена_матриця, допоміжна_інформація)
                    Console.WriteLine("A^-1:");
                    PrintMatrix(inv);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
                Console.WriteLine();
            }

            // Task 2 (rank) — 2 приклади
            var rankTests = new List<double[,]>
            {
                new double[,] { { 1, 2, 3, 4 }, { 2, 4, 6, 8 } }, // rank 1
                new double[,] { { 2, 5, 4 }, { -3, 1, -2 }, { -1, 6, 2 } }, // rank 2
            };

            for (int t = 0; t < rankTests.Count; t++)
            {
                Console.WriteLine($"[Завдання 2] Приклад {t + 1}: A");
                PrintMatrix(rankTests[t]);
                var (rank, _) = RankByElimination(rankTests[t], verbose: false);//приводить матрицю до ступінчастого вигляду. рахує кількість ненульових рядків
                Console.WriteLine($"rank(A) = {rank}");
                Console.WriteLine();
            }

            // Task 3 (solve) — 2 приклади
            var solveA1 = new double[,] { { 5, -3, 7 }, { -1, 4, 3 }, { 6, -2, 5 } };
            var solveB1 = new double[] { 13, 13, 12 }; // X=(1,2,2)
            Console.WriteLine("[Завдання 3] Приклад 1: AX=B");
            PrintMatrix(solveA1);//Метод проходить по всіх рядках і стовпцях і виводить матрицю.
            Console.WriteLine("B:");
            PrintVector(solveB1);//PrintVector виводить елементи масиву по порядку.
            var (inv1, _) = InvertByGaussJordan(solveA1, verbose: false);//Обчислення оберненої матриці 
            var x1 = Multiply(inv1, solveB1);//Множення A⁻¹ на B. проходить по рядках inv1. множить кожен рядок на вектор B
            Console.WriteLine("X:");
            PrintVector(x1);
            Console.WriteLine();

            var solveA2 = new double[,] { { 6, 2, 5 }, { -3, 4, -1 }, { 1, 4, 3 } };
            var solveB2 = new double[] { 1, 6, 6 }; // X=(-1,1,1)
            Console.WriteLine("[Завдання 3] Приклад 2: AX=B");
            PrintMatrix(solveA2);
            Console.WriteLine("B:");
            PrintVector(solveB2);
            var (inv2, _) = InvertByGaussJordan(solveA2, verbose: false);
            var x2 = Multiply(inv2, solveB2);
            Console.WriteLine("X:");
            PrintVector(x2);
            Console.WriteLine();

            Pause();
        }

        // ---------------------- Core linear algebra ----------------------

        /// <summary>
        /// Inverse via Gauss–Jordan on augmented matrix [A|I].
        /// Returns (inverse, protocolLines).
        /// </summary>
        private static (double[,] inverse, List<string> protocol) InvertByGaussJordan(double[,] A, bool verbose)
        {
            int n = A.GetLength(0);
            if (A.GetLength(1) != n) throw new ArgumentException("A must be square.");//Перевіряється, що матриця квадратна (n × n).

            // Build augmented matrix [A | I]
            double[,] aug = new double[n, 2 * n];//Створення розширеної матриці
            for (int i = 0; i < n; i++) //Копіювання матриці A в ліву частину
                for (int j = 0; j < n; j++)
                aug[i, j] = A[i, j];

            for (int i = 0; i < n; i++)//Створення одиничної матриці справа
                aug[i, n + i] = 1.0;

            var protocol = new List<string>();
            if (verbose)
            {
                protocol.Add("Початковий вигляд розширеної матриці [A | I]:");
                protocol.Add(MatrixToString(aug));
            }

            // Gauss–Jordan
            for (int col = 0, row = 0; col < n && row < n; col++, row++)
            {
                // Find pivot (partial pivoting)
                int pivotRow = row;
                double bestAbs = Math.Abs(aug[pivotRow, col]); //елемент у поточному рядку і поточному стовпці
                for (int r = row + 1; r < n; r++)//Перебір нижніх рядків
                {
                    double v = Math.Abs(aug[r, col]);//Обчислення модуля поточного елемента
                    if (v > bestAbs)//Порівняння з поточним максимумом
                    {
                        bestAbs = v;//новий максимум
                        pivotRow = r;//запам’ятовуємо номер цього рядка
                    }
                }

                if (bestAbs < Eps) //Якщо весь стовпець “пустий” (елемент < Eps), матриця вироджена і оберненої матриці немає:
                    throw new InvalidOperationException("Матриця вироджена (det = 0), обернена не існує.");

                if (pivotRow != row) //Якщо півот знаходиться не в поточному рядку, міняємо рядки місцями.
                {
                    SwapRows(aug, pivotRow, row);
                    if (verbose)
                    {
                        protocol.Add($"Крок {col + 1}. Перестановка рядків: R{row + 1} <-> R{pivotRow + 1} (щоб вибрати розв'язувальний елемент).");
                        protocol.Add(MatrixToString(aug));
                    }
                }

                double pivot = aug[row, col];
                if (Math.Abs(pivot - 1.0) > Eps)//Перевірка, чи потрібно нормувати
                {
                    DivideRow(aug, row, pivot);//Нормування рядка
                    if (verbose)
                    {
                        protocol.Add($"Крок {col + 1}. Нормування розв'язувального елемента a{row + 1}{col + 1} = {pivot:0.###}: R{row + 1} := R{row + 1} / {pivot:0.###}");
                        protocol.Add(MatrixToString(aug));
                    }
                }
                else if (verbose)
                {
                    protocol.Add($"Крок {col + 1}. Розв'язувальний елемент a{row + 1}{col + 1} = 1, нормування не потрібне.");
                }

                // Eliminate other rows
                for (int r = 0; r < n; r++)//перебираємо всі рядки матриці:
                {
                    if (r == row) continue;//Поточний рядок містить pivot = 1. Його змінювати не потрібно.
                    double factor = aug[r, col];//Це елемент, який треба занулити
                    if (Math.Abs(factor) < Eps) continue;

                    AddRowMultiple(aug, r, row, -factor);//Основна операція занулення
                    if (verbose)
                    {
                        protocol.Add($"Занулення елемента в рядку {r + 1}, стовпці {col + 1}: R{r + 1} := R{r + 1} - ({factor:0.###})·R{row + 1}");
                        protocol.Add(MatrixToString(aug));
                    }
                }
            }

            // Extract inverse from right side
            double[,] inv = new double[n, n];//Створення масиву для оберненої матриці
            for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)      //Подвійний цикл копіювання
                    inv[i, j] = aug[i, n + j];

            return (inv, protocol);
        }

        /// <summary>
        /// Rank via elimination to row echelon form.
        /// Returns (rank, protocolLines).
        /// </summary>
        private static (int rank, List<string> protocol) RankByElimination(double[,] A, bool verbose)//Ця функція обчислює ранг матриці методом елімінації Гаусса та (опційно) формує протокол перетворень.
        {
            int m = A.GetLength(0);// кількість рядків
            int n = A.GetLength(1);// кількість стовпців

            double[,] a = (double[,])A.Clone();//копія матриці для роботи
            var protocol = new List<string>();

            if (verbose)
            {
                protocol.Add("Початкова матриця A:");
                protocol.Add(MatrixToString(a));
            }

            int rank = 0;//поточний ранг матриці.
            int row = 0;//поточний рядок, який ми обробляємо.

            //Проходимо по кожному стовпцю. Зупиняємося, якщо закінчили рядки (row >= m) або стовпці (col >= n).
            for (int col = 0; col < n && row < m; col++)
            {
                // Find pivot row for this column
                int pivotRow = -1; //рядок з опорним елементом.
                double bestAbs = 0;//його абсолютне значення.
                for (int r = row; r < m; r++)
                {
                    double v = Math.Abs(a[r, col]);
                    if (v > bestAbs)
                    {
                        bestAbs = v;
                        pivotRow = r;
                    }
                }

                if (pivotRow == -1 || bestAbs < Eps) continue; // якщо опорного немає — пропускаємо стовпець

                // Обмін рядків (якщо потрібно)
                if (pivotRow != row)
                {
                    SwapRows(a, pivotRow, row);
                    if (verbose)
                    {
                        protocol.Add($"Обираємо опорний елемент у стовпці {col + 1}, переставляємо рядки: R{row + 1} <-> R{pivotRow + 1}");
                        protocol.Add(MatrixToString(a));
                    }
                }

                // Нормалізація опорного рядка (Ділимо весь рядок на значення опорного елемента, щоб опорний елемент став 1.)
                double pivot = a[row, col];
                DivideRow(a, row, pivot);
                if (verbose)
                {
                    protocol.Add($"Нормуємо опорний елемент a{row + 1}{col + 1}={pivot:0.###}: R{row + 1} := R{row + 1} / {pivot:0.###}");
                    protocol.Add(MatrixToString(a));
                }

                // Занулення елементів нижче опорного
                for (int r = row + 1; r < m; r++)
                {
                    double factor = a[r, col];//factor — це значення елемента у стовпці col у рядку r, який треба занулити.
                    if (Math.Abs(factor) < Eps) continue;
                    AddRowMultiple(a, r, row, -factor);//Занулення елемента
                    if (verbose) //Логування кроку (якщо verbose)
                    {
                        protocol.Add($"Занулюємо елемент нижче опорного: R{r + 1} := R{r + 1} - ({factor:0.###})·R{row + 1}");
                        protocol.Add(MatrixToString(a));//MatrixToString(a) — допоміжна функція, яка перетворює матрицю на текст для відображення.
                    }
                }
                //Збільшення рангу і переход до наступного рядка
                rank++;
                row++;
            }

            return (rank, protocol);
        }

        private static double[] Multiply(double[,] A, double[] x)//Множить матрицю A розміром m×n на вектор x довжини n і повертає вектор y довжини m.
        {
            int m = A.GetLength(0);//кількість рядків матриці.
            int n = A.GetLength(1);//кількість стовпців матриці.
            if (x.Length != n) throw new ArgumentException("Vector length mismatch.");//Перевірка: число елементів у векторі x повинно збігатися з кількістю стовпців матриці.
            double[] y = new double[m];//Створюємо результат y, який буде мати таку ж кількість елементів, як рядків у матриці.
            for (int i = 0; i < m; i++)   //Проходимо по кожному рядку матриці A. Для рядка i обчислюємо скалярний добуток рядка з вектора
            {                              //Записуємо результат у відповідний елемент вектора y.
                double sum = 0;
                for (int j = 0; j < n; j++) sum += A[i, j] * x[j];
                y[i] = sum;
            }
            return y;
        }

        private static double[] Multiply(double[,] A, double[] x, int digits)//Те саме множення матриці на вектор, але з округленням результатів до digits знаків після коми.
        {
            var y = Multiply(A, x);  //Використовуємо першу функцію для класичного множення матриці на вектор.
            for (int i = 0; i < y.Length; i++) y[i] = Math.Round(y[i], digits);  //Округлюємо кожен елемент вектора y до digits знаків після коми.
            return y;
        }

        // ---------------------- Row operations ----------------------
        private static void SwapRows(double[,] m, int r1, int r2)
        {
            int cols = m.GetLength(1);//GetLength(1) повертає кількість стовпців у масиві (другий вимір).
            for (int c = 0; c < cols; c++)
            {                                     //Проходимо по всіх стовпцях c і міняємо значення в рядках r1 і r2 за допомогою кортежного обміну.
                (m[r1, c], m[r2, c]) = (m[r2, c], m[r1, c]);
            }
        }

        private static void DivideRow(double[,] m, int r, double divisor)
        {
            int cols = m.GetLength(1);
            for (int c = 0; c < cols; c++) m[r, c] /= divisor;
            CleanupSmall(m, r);
        }

        // R_target := R_target + factor * R_source
        private static void AddRowMultiple(double[,] m, int target, int source, double factor)
        {
            int cols = m.GetLength(1);//GetLength(1) повертає кількість стовпців у матриці.
            for (int c = 0; c < cols; c++) m[target, c] += factor * m[source, c]; //Кожен елемент рядка r ділиться на divisor
            CleanupSmall(m, target);//обнуляє елементи, що дуже близькі до нуля, щоб уникнути помилок округлення
        }

        private static void CleanupSmall(double[,] m, int r)
        {
            int cols = m.GetLength(1);//GetLength(1) — кількість стовпців у матриці.
            for (int c = 0; c < cols; c++)               //Для кожного елемента рядка перевіряємо, чи його абсолютне значення менше 1e-12
                if (Math.Abs(m[r, c]) < 1e-12) m[r, c] = 0.0;     //Якщо так — обнуляємо його (0.0).
        }

        // ---------------------- I/O helpers ----------------------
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
