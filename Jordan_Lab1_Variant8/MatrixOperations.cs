using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jordan_Lab1_Variant8
{
    class MatrixOperations
    {
        public static double Eps { get; private set; }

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
                protocol.Add( MatrixToString(aug));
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

        internal static string MatrixToString(double[,] m)
        {
            int rows = m.GetLength(0);
            int cols = m.GetLength(1);
            var sb = new StringBuilder();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(m[i, j].ToString("0.###").PadLeft(10)); // форматування для акуратного виводу
                }
                sb.AppendLine();
            }
            return sb.ToString();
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

       

    }
}
