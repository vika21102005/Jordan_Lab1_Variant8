using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jordan_Lab1_Variant8
{
    class Task
    {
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

        private static void PrintMatrix(double[,] inv)
        {
            throw new NotImplementedException();
        }

        private static void PrintProtocol(List<string> protocol)
        {
            throw new NotImplementedException();
        }

        private static bool ReadYesNo(string v, bool defaultYes)
        {
            throw new NotImplementedException();
        }

        private static double[,] ReadMatrix(int n1, int n2, string v)
        {
            throw new NotImplementedException();
        }

        private static int ReadInt(string v, int min, int max)
        {
            throw new NotImplementedException();
        }

        private static (double[,] inv, List<string> protocol) InvertByGaussJordan(double[,] a, bool verbose)
        {
            throw new NotImplementedException();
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

        private static (object rank, List<string> protocol) RankByElimination(double[,] a, bool verbose)
        {
            throw new NotImplementedException();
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

        private static void PrintVector(double[] x)
        {
            throw new NotImplementedException();
        }

        private static double[] ReadVector(int n, string v)
        {
            throw new NotImplementedException();
        }

        private static double[] Multiply(double[,] inv, double[] b)
        {
            throw new NotImplementedException();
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
        // ---------------------- Helper Methods ----------------------
        

        private static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey();
        }
    }

}

